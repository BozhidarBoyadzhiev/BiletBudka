using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportProject.DAL.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string TypeOfVehicle { get; set; }
        public string DeparturePlace { get; set; }
        public string ArrivalPlace { get; set; }
        public double TicketPrice { get; set; }

        public SqlDateTime DepartureDate { get; set; }

        public SqlDateTime ArrivalDate { get; set; }

        public bool Passed { get; set; }

        public Ticket()
        {
            Id = 0;
            TypeOfVehicle = "NotDefined";
            DeparturePlace = "NotDefined";
            ArrivalPlace = "NotDefined";
            TicketPrice = 0;
            DepartureDate = new SqlDateTime();
            ArrivalDate = new SqlDateTime();
            Passed = false;
        }

        public override string ToString()
        {
            return Id + "," + TypeOfVehicle + "," + DeparturePlace + "," + ArrivalPlace + "," + TicketPrice + "," + DepartureDate + "," + ArrivalDate + "," + Passed;
        }
    }
}
