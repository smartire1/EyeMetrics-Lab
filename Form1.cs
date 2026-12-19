using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using TobiiForm.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TobiiForm
{
    public partial class Form1 : Form
    {
        // Radice che contiene la cartella "utils": valida sia in sviluppo (bin\...\) sia nell'export portable
        private readonly String RelPath = ResolveRelPath();

        // Esito di uno script Python: output, errori ed exit code per rendere visibili i fallimenti
        private sealed class ScriptResult
        {
            public string FileName { get; set; } = string.Empty;
            public string Arguments { get; set; } = string.Empty;
            public string WorkingDirectory { get; set; } = string.Empty;
            public string StandardOutput { get; set; } = string.Empty;
            public string StandardError { get; set; } = string.Empty;
            public int ExitCode { get; set; }

            public bool Succeeded => ExitCode == 0;
            public string CommandLine => FileName + " " + Arguments;

            public string ToDiagnosticMessage(string title)
            {
                string stdout = string.IsNullOrWhiteSpace(StandardOutput) ? "<empty>" : StandardOutput.Trim();
                string stderr = string.IsNullOrWhiteSpace(StandardError) ? "<empty>" : StandardError.Trim();
                return $"{title}\n\nExit code: {ExitCode}\nWorking directory:\n{WorkingDirectory}\n\nCommand:\n{CommandLine}\n\nSTDOUT:\n{stdout}\n\nSTDERR:\n{stderr}";
            }
        }


        //Gestione Tobii
        private TobiiManager TobiiManager;                                                                              
        private bool _isTracking = false;
        private bool _isanalyzing = false;
        private List<Point> gazePoints = new List<Point>();         // lista completa di coordinate sull'immagine (cambia ad ogni sessione, riempita da gazedatas)
        private List<GazeData> gazeDatas = new List<GazeData>();    // lista completa dei dati di gaze raccolti (cambia ad ogni sessione)
        private List<PupilData> pupilDatas = new List<PupilData>(); // INSUFFICIENT LICENSE


        //Gestione path/Bitmap  
        private String _currentImagePath;                           // Path immagine retina originale
        private String _currentHeatmapPath;                         // Path heatmap generata PNG
        private String _currentXAIPath;                             // Path immagine XAI

        private Bitmap _currentImageBitmap;                         // Bitmap immagine retina originale 
        private Bitmap _currentHeatmapBitmap;                       // Bitmap heatmap generata overlay   
        private Bitmap _currentXAIbitmap;                           // Bitmap XAI 

        private Bitmap _currentMergedBitmap;                        // Bitmap immagine retina originale overlay heatmap + XAI (ridondante)

        private bool showOnMain = false;                            // gestore miniatura tracker
        private bool showOnMain1 = false;                           // gestore miniatura XAI


        //metadata
        private String _currentPathToJsonMask;                      // percorso file json (AOI.json, cambia ad ogni sessione)
        private String pathToMetadata;                              // inizializzato dopo l'avvio. punta alla cartella creata/aperta dell'utente inserito dopo il primo avvio
        private String userName;                                    // nome utente inserito all'avvio
        private String _ImageID;                                    // nome immagine scelta (cambia ad ogni nuovo caricamento)
        private String _currentWorkDirectory;                       // cartella di lavoro per la sessione corrente
        private DateTime sessionStartTime;
        private DateTime sessionEndTime;

        //XAI
        private List<MetricRecord> _metricRecords;                  // lista metrics.csv generato da XAI

        private double? _currentNssValue;                           // ultima NSS calcolata (null = non calcolabile)

        //Gestore Script PYTHON
        private String AnacondaPath;                                // il nome "conda" è rimasto per convenzione: ora è un venv portable


        // Risale le cartelle dalla directory dell'eseguibile e sceglie quella che contiene "utils":
        // prima quella con il modello, poi quella con venv + script, altrimenti la prima trovata
        private static string ResolveRelPath()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var candidates = new List<string>();

            for (var dir = new DirectoryInfo(baseDirectory); dir != null; dir = dir.Parent)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "utils")))
                    candidates.Add(dir.FullName);
            }

            string withModel = candidates.FirstOrDefault(p =>
                File.Exists(Path.Combine(p, "utils", "XAI_VIS", "best_dinov2_model_con_preprocessing.pth")));
            if (withModel != null) return withModel;

            string withPython = candidates.FirstOrDefault(p =>
                File.Exists(Path.Combine(p, "utils", "conda", "venv", "Scripts", "python.exe")) &&
                File.Exists(Path.Combine(p, "utils", "XAI_VIS", "main.py")));
            if (withPython != null) return withPython;

            return candidates.FirstOrDefault() ?? baseDirectory;
        }

        private ProcessStartInfo CreatePythonStartInfo(string arguments, string workingDirectory)
        {
            return new ProcessStartInfo
            {
                FileName = AnacondaPath,
                Arguments = arguments,
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
        }

        private static ScriptResult RunScript(ProcessStartInfo startInfo)
        {
            using (var process = Process.Start(startInfo))
            {
                if (process == null)
                    throw new InvalidOperationException("Unable to start process: " + startInfo.FileName + " " + startInfo.Arguments);

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                return new ScriptResult
                {
                    FileName = startInfo.FileName,
                    Arguments = startInfo.Arguments,
                    WorkingDirectory = startInfo.WorkingDirectory,
                    StandardOutput = output,
                    StandardError = error,
                    ExitCode = process.ExitCode
                };
            }
        }

        private static async Task<ScriptResult> RunScriptAsync(ProcessStartInfo startInfo)
        {
            using (var process = Process.Start(startInfo))
            {
                if (process == null)
                    throw new InvalidOperationException("Unable to start process: " + startInfo.FileName + " " + startInfo.Arguments);

                string output = await process.StandardOutput.ReadToEndAsync();
                string error = await process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync();

                return new ScriptResult
                {
                    FileName = startInfo.FileName,
                    Arguments = startInfo.Arguments,
                    WorkingDirectory = startInfo.WorkingDirectory,
                    StandardOutput = output,
                    StandardError = error,
                    ExitCode = process.ExitCode
                };
            }
        }


        public Form1()
        {
            InitializeComponent();

            AnacondaPath = Path.Combine(RelPath, "utils", "conda", "venv", "Scripts", "python.exe");

            pupilDatas.Clear();
            gazeDatas.Clear();

            TobiiManager = new TobiiManager();
            TobiiManager.SessionCompleted += OnSessionCompleted;

            buttonStartStop.Text = "Start";

            pathToMetadata = Path.Combine(RelPath, "utils", "Temp");

        }
         
        private void Form1_Load(object sender, EventArgs e)
        {
            
            userName = Interaction.InputBox("Codice utente:", "Accesso utente", "");

            if (string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("Nome utente non valido. L'app verrà chiusa.");
                Application.Exit();
            }
            else
            {
                // Crea la cartella utente se non esiste
                Directory.CreateDirectory(Path.Combine(pathToMetadata, userName));
                pathToMetadata = Path.Combine(pathToMetadata, userName);
            }

        }

        #region Gestione Tracker Tobii
        // Avvia il tracking; se il Tobii non è disponibile avvisa l'utente e ripristina lo stato del pulsante
        private bool StartTrackingSession()
        {
            try
            {
                TobiiManager.Start();
                sessionStartTime = DateTime.Now;
                buttonStartStop.Text = "Stop";
                _isTracking = true;
                return true;
            }
            catch (Exception ex)
            {
                _isTracking = false;
                buttonStartStop.Text = "Start";
                MessageBox.Show("No eye tracker detected. Please connect the Tobii device and try again.\n\nDetails: " + ex.Message,
                    "Eye tracker not detected", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
        }

        private void buttonStartStop_Click(object sender, EventArgs e)
        {
            if (!_isTracking)
            {
                if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString().Equals("Tracker"))
                {
                    if (pictureBox1.Image != null)
                    {
                        StartTrackingSession();
                    }
                    else
                    {
                        MessageBox.Show("Please load an image before starting tracking.");
                    }
                }
                else if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString().Equals("XAI-VIS"))
                {
                    if (!string.IsNullOrEmpty(_currentImagePath))
                    {
                        RunPythonAnalysisAsync(_currentImagePath);
                    }
                    else
                    {
                        MessageBox.Show("Please load an image before starting tracking.");
                    }
                }
                else if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString().Equals("Tracker + XAI-VIS"))
                {
                    if (!string.IsNullOrEmpty(_currentImagePath))
                    {
                        // l'analisi XAI parte solo se il tracking è stato avviato
                        if (StartTrackingSession())
                        {
                            RunPythonAnalysisAsync(_currentImagePath);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please load an image before starting tracking.");
                    }
                }
                else if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString().Equals("XAI Demo Mode"))
                {
                    if (!string.IsNullOrEmpty(_currentImagePath))
                    {
                        LoadXaiDemoModeAsync();
                    }
                    else
                    {
                        MessageBox.Show("Please load an image before starting tracking.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select an eye tracker model.");
                    return;
                }
            }
            else
            {
                TobiiManager.Stop();
                buttonStartStop.Text = "Start";
                _isTracking = false;                
            }
        }
        private async void OnSessionCompleted(List<GazeData> gaze, List<PupilData> pupil)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnSessionCompleted(gaze, pupil)));
                return;
            }

            gazePoints.Clear();

            String sessionId = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
            Directory.CreateDirectory(Path.Combine(pathToMetadata, sessionId));
            _currentWorkDirectory = Path.Combine(pathToMetadata, sessionId);            // cartella di lavoro per la sessione corrente

            gazeDatas = gaze;
            pupilDatas = pupil;
            sessionEndTime = DateTime.Now;
            TobiiManager_GazeUpdated(gazeDatas);                                // aggiorna la lista di punti di gaze relativi all'immagine

            // NSS ricalcolata con i punti della sessione appena terminata (se esiste una saliency map)
            double? nssValue = await TryUpdateNssAsync();

            SessionMetadata metadata = new SessionMetadata
            {
                UserName = userName,
                SessionId = sessionId,
                ImageName = _ImageID,
                StartTime = sessionStartTime,
                EndTime = sessionEndTime,
                GazePointsCount = gazeDatas.Count,
                numGazePointsOnImage = gazePoints.Count,
                InvalidGazePointsCount = gazeDatas.Count(gd => !gd.IsValid),
                Notes = (nssValue.HasValue ? "NSS: " + Math.Round(nssValue.Value, 4) : "NSS: not calculated") + "      ---      Pupil data not available | INSUFFICIENT LICENSE",

            };


            HeatMapLoaderAsync(_currentWorkDirectory);                                  // genera la heatmap in modo asincrono
            SaveMetadata(metadata);                                             // salva il file di metadata in formato json
        }


        private void SaveMetadata(SessionMetadata metadata)
        {
            var json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(_currentWorkDirectory, (DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss"))) + ".json", json);
        }

        private async void HeatMapLoaderAsync(String path)
        {
            using (StreamWriter writer = new StreamWriter(Path.Combine(_currentWorkDirectory, "GazePoints.csv")))
            {
                foreach (Point p in gazePoints)
                {
                    // Scrive una riga CSV con il formato "x,y"
                    writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0},{1}", p.X, p.Y));
                }
            }

            try
            {
                progressBar2.Style = ProgressBarStyle.Marquee;
                progressBar2.MarqueeAnimationSpeed = 30;
                progressBar2.Visible = true;

                string result = await Task.Run(() => HeatMapLoader(path));          // esegue la generazione della heatmap in un task separato, il path è la cartella di lavoro + sessione corrente
                if (result.Equals("0"))
                {
                    _currentHeatmapBitmap = new Bitmap(_currentHeatmapPath);        // carica la nuova heatmap generata come bitmap
                    _currentImageBitmap = new Bitmap(_currentImagePath);            // carica l'immagine originale come bitmap
                    using (Graphics g = Graphics.FromImage(_currentImageBitmap))
                    {
                        g.DrawImage(_currentHeatmapBitmap, new Point(0, 0)); // posizione overlay
                    }
                    pictureBox2.Image = _currentImageBitmap;
                }

                progressBar2.Visible = false;
            }
            catch (Exception ex)
            {
                progressBar2.Visible = false;
                MessageBox.Show("Error :\n" + ex.Message);
            }
        }

        private String HeatMapLoader(String path)
        {
            string csvPath = Path.Combine(path, "GazePoints.csv");
            string outputName = Path.Combine(path, "heatmap_output.png");
            string outputAIO = Path.Combine(path, "AOI.json");

            //zona rossa
            var psi = CreatePythonStartInfo($"gazeheatplot.py \"{csvPath}\" 512 512 -o \"{outputName}\"",
                                            Path.Combine(RelPath, "utils", "GazePointHeatMap-master"));

            if (_currentHeatmapBitmap != null) { _currentHeatmapBitmap.Dispose(); }                             //questo perche lo ricreo ad ogni nuova heatmap
            if (_currentXAIbitmap != null) _currentMergedBitmap = new Bitmap(_currentXAIbitmap);                //questo perche se c'è gia l'analisi XAI ricreo la merged ad ogni nuova heatmap (la merged parte dal bitmap generato da XAI)

            ScriptResult result = RunScript(psi);
            if (result.Succeeded)
            {
                _currentPathToJsonMask = outputAIO;
                _currentHeatmapPath = outputName;                                                               // salvo il path della heatmap generata (che sicuramente avrà un nuovo percorso | nuova sessione)
                return "0";
            }

            MessageBox.Show(result.ToDiagnosticMessage("Heatmap generation failed."));
            return "Error:\n" + result.StandardError;
        }

        private void TobiiManager_GazeUpdated(List<GazeData> gaze)
        {
            foreach (GazeData g in gaze.Where(g => g.IsValid))
            {
                int screenX = (int)(g.X * Screen.PrimaryScreen.Bounds.Width);
                int screenY = (int)(g.Y * Screen.PrimaryScreen.Bounds.Height);

                var boxScreenRect = pictureBox1.RectangleToScreen(pictureBox1.ClientRectangle);

                if (boxScreenRect.Contains(screenX, screenY))
                {
                    int localX = screenX - boxScreenRect.Left;
                    int localY = screenY - boxScreenRect.Top;

                    Rectangle imageRect = GetImageRectangleInPictureBox(pictureBox1);

                    // Verifica che il punto locale rientri nel rettangolo dell'immagine scala
                    if (imageRect.Contains(localX, localY))
                    {
                        // Calcola coordinate relative all'immagine originale 512x512
                        int xImage = (localX - imageRect.Left) * 512 / imageRect.Width;
                        int yImage = (localY - imageRect.Top) * 512 / imageRect.Height;

                        // Ora xImage e yImage sono coordinate corrette nell'immagine retina originale

                        // Salva o usa i punti (xImage, yImage)
                        gazePoints.Add(new Point(xImage, yImage));
                    }
                }
            }
        }

        private Rectangle GetImageRectangleInPictureBox(PictureBox pb)
        {
            if (pb.Image == null) return Rectangle.Empty;

            // Dimensioni originali dell'immagine
            int imageWidth = pb.Image.Width;
            int imageHeight = pb.Image.Height;

            // Dimensioni della PictureBox
            int boxWidth = pb.Width;
            int boxHeight = pb.Height;

            float imageAspect = (float)imageWidth / imageHeight;
            float boxAspect = (float)boxWidth / boxHeight;

            int drawWidth, drawHeight;
            int offsetX = 0, offsetY = 0;

            if (imageAspect > boxAspect)
            {
                // Immagine più larga proporzionalmente
                drawWidth = boxWidth;
                drawHeight = (int)(boxWidth / imageAspect);
                offsetY = (boxHeight - drawHeight) / 2;
            }
            else
            {
                // Immagine più alta proporzionalmente
                drawHeight = boxHeight;
                drawWidth = (int)(boxHeight * imageAspect);
                offsetX = (boxWidth - drawWidth) / 2;
            }

            return new Rectangle(offsetX, offsetY, drawWidth, drawHeight);
        }

        private void clearInstance()
        {
            DialogResult result = MessageBox.Show("Sei sicuro di voler procedere?\nQuesta azione cancellera tutti i dati di questa istanza", "Conferma azione", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (!_isTracking && !_isanalyzing)
                {
                    gazePoints.Clear();
                    pictureBox2.Image = null;
                    pictureBox1.Image = null;
                    pictureBox3.Image = null;

                    _currentImagePath = null;
                    _currentHeatmapPath = null;
                    _currentXAIPath = null;

                    if (_currentHeatmapBitmap != null) _currentHeatmapBitmap.Dispose();
                    if (_currentImageBitmap != null) _currentImageBitmap.Dispose();
                    if (_currentXAIbitmap != null) _currentXAIbitmap.Dispose();
                    if (_currentMergedBitmap != null) _currentMergedBitmap.Dispose();
                    _currentHeatmapBitmap = null;
                    _currentImageBitmap = null;
                    _currentXAIbitmap = null;
                    _currentMergedBitmap = null;

                    showOnMain = false;
                    showOnMain1 = false;

                    pictureBox2.Invalidate();
                    pictureBox3.Invalidate();

                    Predizione.Text = $"Classe Predetta ";
                    Confidence.Text = $"Confidence ";
                    Precision.Text = $"Precision ";
                    Recall.Text = $"Recall ";
                    F1.Text = $"F1-score ";
                    NSSLabel.Text = $"NSS: 0.0";
                    _currentNssValue = null;

                    string filePath = Path.Combine(RelPath, "utils", "XAI_VIS", "Xai_Vis", "gradcam_default_perc_95", "metrics", "metrics.csv");

                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    // la saliency appartiene all'immagine appena rimossa: non va riusata per la prossima
                    string saliencyMapPath = GetSaliencyMapPath();
                    if (File.Exists(saliencyMapPath))
                    {
                        File.Delete(saliencyMapPath);
                    }

                }
                else MessageBox.Show("Please stop tracking or analysis before clearing.");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            clearInstance();
        }
        #endregion

        #region Gestione Immagini e UI
        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Immagini|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {

                    if(pictureBox1.Image != null)    clearInstance();
                    _ImageID = Path.GetFileNameWithoutExtension(ofd.FileName);
                    _currentImagePath = ofd.FileName;
                    _currentImageBitmap = new Bitmap(ofd.FileName);
                    pictureBox1.Image = _currentImageBitmap;
                    pictureBox2.Image = _currentImageBitmap;
                }
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            if (showOnMain)
            {
                int borderThickness = 4;
                Color borderColor = Color.DarkRed;

                using (Pen pen = new Pen(borderColor, borderThickness))
                {
                    Rectangle rect = pictureBox2.ClientRectangle;
                    rect.Width -= 1;
                    rect.Height -= 1;
                    e.Graphics.DrawRectangle(pen, rect);
                }
            }
        }

        private void pictureBox3_Paint(object sender, PaintEventArgs e)
        {
            if (showOnMain1)
            {
                int borderThickness = 4;
                Color borderColor = Color.DarkRed;

                using (Pen pen = new Pen(borderColor, borderThickness))
                {
                    Rectangle rect = pictureBox3.ClientRectangle;
                    rect.Width -= 1;
                    rect.Height -= 1;
                    e.Graphics.DrawRectangle(pen, rect);
                }
            }
        }

        private void UpdateMainImage()
        {
            if (showOnMain)
            {
                if (showOnMain1)
                {
                    using (Graphics g = Graphics.FromImage(_currentMergedBitmap))
                    {
                        g.DrawImage(_currentHeatmapBitmap, new Point(0, 0));
                    }
                    pictureBox1.Image = _currentMergedBitmap;
                    _currentMergedBitmap = new Bitmap(_currentXAIbitmap);
                }
                else
                {
                    pictureBox1.Image = pictureBox2.Image;
                }
            }
            else
            {
                if (showOnMain1)
                {
                    pictureBox1.Image = pictureBox3.Image;
                }
                else
                {
                    pictureBox1.Image = Image.FromFile(_currentImagePath);
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (_currentHeatmapPath == null) return;
            showOnMain = !showOnMain;
            pictureBox2.Invalidate();
            UpdateMainImage();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (pictureBox3.Image == null) return;
            pictureBox3.Invalidate();
            showOnMain1 = !showOnMain1;
            UpdateMainImage();
        }


        private void progressBar1_Click(object sender, EventArgs e)
        {
            // Gestione click sulla progress bar
        }
        #endregion

        #region Funzionalità XAI
        private ScriptResult RunPythonAnalysis(string imagePath)
        {
            return RunScript(CreatePythonStartInfo($"main.py \"{imagePath}\"", Path.Combine(RelPath, "utils", "XAI_VIS")));
        }

        private async void RunPythonAnalysisAsync(string imagePath)
        {
            try
            {
                progressBar1.Style = ProgressBarStyle.Marquee;
                progressBar1.MarqueeAnimationSpeed = 30;
                progressBar1.Visible = true;
                _isanalyzing = true;
                _currentNssValue = null;

                // rimuove la saliency precedente: la NSS deve usare solo quella della nuova inferenza
                string saliencyMapPath = GetSaliencyMapPath();
                if (File.Exists(saliencyMapPath))
                {
                    File.Delete(saliencyMapPath);
                }

                ScriptResult result = await Task.Run(() => RunPythonAnalysis(imagePath));

                if (!result.Succeeded || result.StandardOutput.Contains("Errore:") || result.StandardOutput.Contains("ERRORE CRITICO"))
                {
                    MessageBox.Show(result.ToDiagnosticMessage("XAI analysis failed."));
                    return;
                }

                await TryUpdateNssAsync();

                fillXAI();
                LoadMetrics(Path.Combine(RelPath, "utils", "XAI_VIS", "Xai_Vis", "gradcam_default_perc_95", "metrics", "metrics.csv"), _ImageID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error running Python script:\n" + ex.Message);
            }
            finally
            {
                progressBar1.Visible = false;
                _isanalyzing = false;
            }
        }

        // saliency esportata da attention_explainer.py per l'ultima inferenza
        private string GetSaliencyMapPath()
        {
            return Path.Combine(RelPath, "utils", "XAI_VIS", "saliency_map.npy");
        }

        // Ricalcola la NSS solo se sono disponibili sia la saliency map sia i gaze point della sessione;
        // altrimenti la NSS resta "non calcolata" (null) invece di un valore fittizio
        private async Task<double?> TryUpdateNssAsync()
        {
            string saliencyMapPath = GetSaliencyMapPath();
            if (!File.Exists(saliencyMapPath) || gazePoints.Count == 0)
            {
                _currentNssValue = null;
                return null;
            }

            double? nss = await ComputeNssAsync(saliencyMapPath);
            _currentNssValue = nss;
            NSSLabel.Text = nss.HasValue ? $"NSS: {Math.Round(nss.Value, 4)}" : "NSS: not calculated";
            return nss;
        }

        private async Task<double?> ComputeNssAsync(string saliencyPath)
        {
            try
            {
                var args = new
                {
                    saliency_path = saliencyPath,
                    gaze_points = gazePoints.Select(p => new { x = p.X, y = p.Y }).ToList(),
                    orig_W = 504,
                    orig_H = 504
                };

                string argsJson = JsonSerializer.Serialize(args);
                string argsEscaped = argsJson.Replace("\"", "\\\"");

                ScriptResult result = await RunScriptAsync(CreatePythonStartInfo($"compute_nss.py \"{argsEscaped}\"",
                                                                                 Path.Combine(RelPath, "utils", "XAI_VIS")));
                if (!result.Succeeded)
                {
                    MessageBox.Show(result.ToDiagnosticMessage("NSS calculation failed."));
                    return null;
                }

                // Estrai NSS dall'ultima riga
                string lastLine = result.StandardOutput
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .LastOrDefault(l => l.StartsWith("NSS:"));
                if (lastLine != null &&
                    double.TryParse(lastLine.Replace("NSS:", "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double nss))
                {
                    return nss;
                }

                MessageBox.Show(result.ToDiagnosticMessage("NSS value was not found in Python output."));
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error running Python script:\n" + ex.Message);
                return null;
            }
        }



        private void fillXAI()
        {
            string percorsoCartella = Path.Combine(Path.Combine(RelPath, "utils", "XAI_VIS", "Xai_Vis", "gradcam_default_perc_95", "full"));
            try
            {
                var files = Directory.GetFiles(percorsoCartella, "*.png")
                    .Where(f => Path.GetFileName(f).ToLower().Contains(_ImageID))
                    .ToArray();

                if (files.Length > 0)
                {
                    LoadXaiImage(files[0]);
                }
                else
                {
                    MessageBox.Show("No XAI output image found for image_id: " + _ImageID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}");
            }
        }

        // Mostra un'immagine XAI (inferenza reale o demo) e ricrea i bitmap usati per il merge con la heatmap
        private void LoadXaiImage(string imagePath)
        {
            pictureBox3.Image?.Dispose();
            pictureBox3.Image = Image.FromFile(imagePath);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;

            _currentXAIbitmap?.Dispose();
            _currentMergedBitmap?.Dispose();
            _currentXAIbitmap = new Bitmap(pictureBox3.Image);
            _currentMergedBitmap = new Bitmap(_currentXAIbitmap);
        }

        #region XAI Demo Mode
        // Attesa simulata per riprodurre i tempi dell'inferenza reale durante le dimostrazioni
        private const int DemoSimulatedDelayMs = 13000;

        // Demo Mode: carica output XAI precalcolati (DemoOutputs/<image_id>/) senza avviare l'inferenza.
        // NB: i risultati NON sono calcolati in tempo reale; la NSS invece è ricalcolata sulla sessione corrente.
        private async void LoadXaiDemoModeAsync()
        {
            try
            {
                progressBar1.Style = ProgressBarStyle.Marquee;
                progressBar1.MarqueeAnimationSpeed = 30;
                progressBar1.Visible = true;
                _isanalyzing = true;
                _currentNssValue = null;

                string demoImagePath = FindDemoXaiImagePath(_ImageID);
                string demoMetricsPath = FindDemoMetricsPath(_ImageID);
                string demoSaliencyPath = FindDemoSaliencyPath(_ImageID);

                if (string.IsNullOrEmpty(demoImagePath) || string.IsNullOrEmpty(demoMetricsPath) || string.IsNullOrEmpty(demoSaliencyPath))
                {
                    MessageBox.Show("No demo AI output found for image_id: " + _ImageID + "\n\nExpected files can be placed in:\n" +
                                    Path.Combine(RelPath, "utils", "XAI_VIS", "DemoOutputs", _ImageID),
                                    "XAI Demo Mode", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                await Task.Delay(DemoSimulatedDelayMs);

                // la saliency demo prende il posto di quella "attiva", così la NSS usa la mappa dell'immagine corrente
                string saliencyMapPath = GetSaliencyMapPath();
                if (!string.Equals(Path.GetFullPath(demoSaliencyPath), Path.GetFullPath(saliencyMapPath), StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(demoSaliencyPath, saliencyMapPath, overwrite: true);
                }

                LoadXaiImage(demoImagePath);
                LoadMetrics(demoMetricsPath, _ImageID);
                await TryUpdateNssAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading XAI Demo Mode:\n" + ex.Message);
            }
            finally
            {
                progressBar1.Visible = false;
                _isanalyzing = false;
            }
        }

        private string FindDemoXaiImagePath(string imageId)
        {
            string demoRoot = Path.Combine(RelPath, "utils", "XAI_VIS", "DemoOutputs");
            string imageDir = Path.Combine(demoRoot, imageId);
            string realOutputDir = Path.Combine(RelPath, "utils", "XAI_VIS", "Xai_Vis", "gradcam_default_perc_95", "full");

            return FindFirstExistingFile(
                new[]
                {
                    Path.Combine(imageDir, "xai_full.png"),
                    Path.Combine(imageDir, imageId + "_final_analysis_full.png")
                },
                new[]
                {
                    Path.Combine(imageDir, "*.png"),
                    Path.Combine(demoRoot, "full", "*" + imageId + "*.png"),
                    Path.Combine(realOutputDir, "*" + imageId + "*.png")
                });
        }

        private string FindDemoMetricsPath(string imageId)
        {
            string demoRoot = Path.Combine(RelPath, "utils", "XAI_VIS", "DemoOutputs");
            string imageDir = Path.Combine(demoRoot, imageId);
            string realMetrics = Path.Combine(RelPath, "utils", "XAI_VIS", "Xai_Vis", "gradcam_default_perc_95", "metrics", "metrics.csv");

            return FindFirstExistingFile(
                new[]
                {
                    Path.Combine(imageDir, "metrics.csv"),
                    Path.Combine(demoRoot, "metrics.csv"),
                    realMetrics
                },
                Array.Empty<string>());
        }

        // nessun fallback sulla saliency globale: una mappa di un'altra immagine falserebbe la NSS
        private string FindDemoSaliencyPath(string imageId)
        {
            string demoRoot = Path.Combine(RelPath, "utils", "XAI_VIS", "DemoOutputs");
            string imageDir = Path.Combine(demoRoot, imageId);

            return FindFirstExistingFile(
                new[]
                {
                    Path.Combine(imageDir, "saliency_map.npy"),
                    Path.Combine(imageDir, imageId + "_saliency_map.npy"),
                    Path.Combine(demoRoot, "saliency", imageId + "_saliency_map.npy")
                },
                Array.Empty<string>());
        }

        // Restituisce il primo file esistente: prima i percorsi esatti, poi i pattern con wildcard
        private string FindFirstExistingFile(IEnumerable<string> exactPaths, IEnumerable<string> searchPatterns)
        {
            foreach (string path in exactPaths)
            {
                if (File.Exists(path)) return path;
            }

            foreach (string pattern in searchPatterns)
            {
                string dir = Path.GetDirectoryName(pattern);
                string filePattern = Path.GetFileName(pattern);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                {
                    string match = Directory.GetFiles(dir, filePattern).FirstOrDefault();
                    if (!string.IsNullOrEmpty(match)) return match;
                }
            }

            return string.Empty;
        }
        #endregion

        private void LoadMetrics(string csvPath, string imageId)
        {
            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    Delimiter = ",",
                    MissingFieldFound = null, // Ignora campi mancanti
                    BadDataFound = null, // Ignora righe con dati malformati
                    PrepareHeaderForMatch = args => args.Header.ToLower() // Case insensitive
                };

                using (var reader = new StreamReader(csvPath))
                using (var csv = new CsvReader(reader, config))
                {
                    // Registra il mapping personalizzato per gestire nomi colonne diversi
                    csv.Context.RegisterClassMap<MetricRecordMap>();

                    _metricRecords = csv.GetRecords<MetricRecord>().ToList();

                    // Cerca la riga con l'image_id richiesto (case insensitive)
                    var row = _metricRecords.FirstOrDefault(r =>
                        r.image_id != null &&
                        r.image_id.Equals(imageId, StringComparison.OrdinalIgnoreCase));

                    if (row == null)
                    {
                        MessageBox.Show($"Nessun record trovato per l'image_id: {imageId}");
                        return;
                    }

                    Predizione.Text = $"Classe Predetta: {row.predicted_class}";
                    Confidence.Text = $"Confidence: {Math.Round(row.confidence * 100, 2)} %";
                    Precision.Text = $"Precision: {Math.Round(row.precision, 2)}";
                    Recall.Text = $"Recall: {Math.Round(row.recall, 2)}";
                    F1.Text = $"F1-score: {Math.Round(row.f1_score, 2)}";
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"File CSV non trovato: {csvPath}");
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Errore di lettura del file: {ex.Message}");
            }
            catch (CsvHelperException ex)
            {
                MessageBox.Show($"Errore nel parsing del CSV: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore imprevisto: {ex.Message}");
            }
        }
        #endregion

        private void btnCreaMaschera_Click(object sender, EventArgs e)
        {
            if (gazePoints.Count == 0)
            {
                MessageBox.Show("Nessun punto di tracciamento disponibile! Avvia prima il tracciamento.");
                return;
            }

            if (string.IsNullOrEmpty(_currentImagePath))
            {
                MessageBox.Show("Carica prima un'immagine!");
                return;
            }

            using (var maskEditor = new MaskEditor(_currentPathToJsonMask, _currentImagePath, _ImageID))
            {
                if (maskEditor.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Maschera creata e salvata con successo!");
                }
            }
        }

        private void exportHeatMapToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void heatMapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveBitmapWithDialog(_currentHeatmapBitmap);
        }
        private void xaiAnalysisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveBitmapWithDialog(_currentXAIbitmap);
        }

        private void mergedResultsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Graphics g = Graphics.FromImage(_currentMergedBitmap))
            {
                g.DrawImage(_currentHeatmapBitmap, new Point(0, 0));
            }
            SaveBitmapWithDialog(_currentMergedBitmap);
            _currentMergedBitmap = new Bitmap(_currentXAIbitmap);
        }


        private void SaveBitmapWithDialog(Bitmap bitmap)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png";
                sfd.Title = "Salva immagine come PNG";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string path = sfd.FileName;
                    bitmap.Save(path, ImageFormat.Png);
                    MessageBox.Show("Immagine salvata con successo!");
                }
            }
        }

        private void xaiMetricsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.Title = "Salva metriche come CSV";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var writer = new StreamWriter(sfd.FileName))
                        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                        {
                            csv.Context.RegisterClassMap<MetricRecordMap>();
                            csv.WriteRecords(_metricRecords);
                        }
                        MessageBox.Show("Salvataggio completato con successo!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Errore nel salvataggio: {ex.Message}");
                    }
                }
            }
        }
    }
}