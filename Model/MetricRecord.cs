using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CsvHelper.Configuration;
using System.Globalization;

namespace TobiiForm.Model
{
    public class MetricRecord
    {
        public string image_id { get; set; }
        public string method { get; set; }
        public int predicted_class { get; set; }
        public double confidence { get; set; }
        public double average_iou { get; set; }
        public double average_coverage { get; set; }
        public double pixel_accuracy { get; set; }
        public int lesion_hits { get; set; }
        public int lesion_total { get; set; }
        public int TP { get; set; }
        public int FP { get; set; }
        public int FN { get; set; }
        public double precision { get; set; }
        public double recall { get; set; }
        public double f1_score { get; set; }
    }

    public sealed class MetricRecordMap : ClassMap<MetricRecord>
    {
        public MetricRecordMap()
        {
            AutoMap(CultureInfo.InvariantCulture);
            // Oppure mapping manuale se necessario:
            /*
            Map(m => m.image_id).Name("image_id");
            Map(m => m.method).Name("method");
            Map(m => m.predicted_class).Name("predicted_class");
            Map(m => m.confidence).Name("confidence");
            Map(m => m.average_iou).Name("average_iou");
            Map(m => m.average_coverage).Name("average_coverage");
            Map(m => m.pixel_accuracy).Name("pixel_accuracy");
            Map(m => m.lesion_hits).Name("lesion_hits");
            Map(m => m.lesion_total).Name("lesion_total");
            Map(m => m.TP).Name("TP");
            Map(m => m.FP).Name("FP");
            Map(m => m.FN).Name("FN");
            Map(m => m.precision).Name("precision");
            Map(m => m.recall).Name("recall");
            Map(m => m.f1_score).Name("f1_score");
            */
        }
    }
}
