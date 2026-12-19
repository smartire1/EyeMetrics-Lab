using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Tobii.StreamEngine;
using TobiiForm.Model;

namespace TobiiForm
{
    internal class TobiiManager
    {
        public static event Action<List<GazeData>, List<PupilData>>? SessionCompleted;

        private static IntPtr _apiContext;
        private static IntPtr _deviceContext;

        private static List<GazeData> _gazePoints = new List<GazeData>();
        private static List<PupilData> _pupilDatas = new List<PupilData>();
        private static int notValidGaze = 0;

        private static CancellationTokenSource _cts;
        private static bool _isRunning = false;

        private static tobii_gaze_point_callback_t _gazeCallback;
        private static tobii_gaze_data_callback_t _Pupil_Data_Callback_T;


        public static IReadOnlyList<GazeData> GazePoints => _gazePoints;
        public static bool IsRunning => _isRunning;

        public static void Start()
        {
            if (_isRunning)
            {
                Console.WriteLine("Tracking is already running.");
                return;
            }


            _gazePoints.Clear();
            _pupilDatas.Clear();
            _cts = new CancellationTokenSource();
            _isRunning = true;

            try
            {
                // Crea contesto e device: ogni errore diventa un'eccezione gestibile dalla UI
                // (Debug.Assert non viene eseguito in Release)
                var result = Interop.tobii_api_create(out _apiContext, null);
                if (result != tobii_error_t.TOBII_ERROR_NO_ERROR)
                    throw new Exception($"Unable to initialize Tobii API: {result}");

                result = Interop.tobii_enumerate_local_device_urls(_apiContext, out var urls);
                if (result != tobii_error_t.TOBII_ERROR_NO_ERROR)
                    throw new Exception($"Unable to enumerate Tobii devices: {result}");
                if (urls.Count == 0) throw new Exception("No eye tracker detected.");

                result = Interop.tobii_device_create(_apiContext, urls[0], Interop.tobii_field_of_use_t.TOBII_FIELD_OF_USE_STORE_OR_TRANSFER_FALSE, out _deviceContext);
                if (result != tobii_error_t.TOBII_ERROR_NO_ERROR)
                    throw new Exception($"Unable to create Tobii device: {result}");

                _gazeCallback = new tobii_gaze_point_callback_t(OnGazePoint);
                result = Interop.tobii_gaze_point_subscribe(_deviceContext, _gazeCallback);
                if (result != tobii_error_t.TOBII_ERROR_NO_ERROR)
                    throw new Exception($"Unable to subscribe to gaze points: {result}");

                // i dati pupillari richiedono una licenza superiore: l'esito non blocca il tracking
                _Pupil_Data_Callback_T = new tobii_gaze_data_callback_t(pupilData);
                result = Interop.tobii_gaze_data_subscribe(_deviceContext, _Pupil_Data_Callback_T);

                // Avvio thread di acquisizione
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    var token = _cts.Token;

                    while (!token.IsCancellationRequested)
                    {
                        result = Interop.tobii_wait_for_callbacks(new[] { _deviceContext });
                        if (result == tobii_error_t.TOBII_ERROR_TIMED_OUT) continue;

                        result = Interop.tobii_device_process_callbacks(_deviceContext);
                    }
                });
            }
            catch
            {
                // ripristina lo stato e libera le risorse native prima di propagare l'errore
                _cts?.Cancel();
                _cts = null;
                _isRunning = false;
                _gazeCallback = null;
                _Pupil_Data_Callback_T = null;

                if (_deviceContext != IntPtr.Zero)
                {
                    Interop.tobii_device_destroy(_deviceContext);
                    _deviceContext = IntPtr.Zero;
                }
                if (_apiContext != IntPtr.Zero)
                {
                    Interop.tobii_api_destroy(_apiContext);
                    _apiContext = IntPtr.Zero;
                }
                throw;
            }
        }

        public static void Stop()
        {
            if (!_isRunning) return;            
            _cts?.Cancel();
            Thread.Sleep(200); // attesa minima per sicurezza

            Interop.tobii_gaze_point_unsubscribe(_deviceContext);
            Interop.tobii_gaze_data_unsubscribe(_deviceContext);
            Interop.tobii_device_destroy(_deviceContext);
            Interop.tobii_api_destroy(_apiContext);

            _gazeCallback = null;
            _isRunning = false;

            SessionCompleted?.Invoke(_gazePoints, _pupilDatas);
        }

        private static void OnGazePoint(ref tobii_gaze_point_t gazePoint, IntPtr userData)
        {
            _gazePoints.Add(new GazeData
                {
                    X = gazePoint.position.x,
                    Y = gazePoint.position.y,
                    Timestamp = gazePoint.timestamp_us,
                    IsValid = gazePoint.validity == tobii_validity_t.TOBII_VALIDITY_VALID
                });
        }

        private static void pupilData(ref tobii_gaze_data_t pupil_data, IntPtr user_data)
        {
            _pupilDatas.Add(new PupilData
            {
                Timestamp = pupil_data.timestamp_tracker_us,

                //variabili di diametro
                LeftDiameter = pupil_data.left.pupil_diameter_mm,
                RightDiameter = pupil_data.right.pupil_diameter_mm,

                //variabili di posizione dallo schermo
                LeftX = pupil_data.left.gaze_point_from_eye_tracker_mm_xyz.x,
                LeftY = pupil_data.left.gaze_point_from_eye_tracker_mm_xyz.y,
                LeftZ = pupil_data.left.gaze_point_from_eye_tracker_mm_xyz.z,
                RightX = pupil_data.right.gaze_point_from_eye_tracker_mm_xyz.x,
                RightY = pupil_data.right.gaze_point_from_eye_tracker_mm_xyz.y,
                RightZ = pupil_data.right.gaze_point_from_eye_tracker_mm_xyz.z,

                //variabili di validità
                LeftValidp = pupil_data.left.pupil_validity == tobii_validity_t.TOBII_VALIDITY_VALID,
                RightValidp = pupil_data.right.pupil_validity == tobii_validity_t.TOBII_VALIDITY_VALID,
                LeftValid = pupil_data.left.gaze_origin_validity == tobii_validity_t.TOBII_VALIDITY_VALID,
                RightValid = pupil_data.right.gaze_origin_validity == tobii_validity_t.TOBII_VALIDITY_VALID
            });
        }
    }
}
