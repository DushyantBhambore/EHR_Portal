using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class SOAPNotes
    {
        public int SoapNotesId { get; set; }
        [ForeignKey("Appoinment")]
        public int AppoinmentId { get; set; }
        public string subjective { get; set; }
        public string objective { get; set; }
        public string assessment { get; set; }
        public string plan { get; set; }

        public Appoinment Appoinment { get; set; }
    }
}
