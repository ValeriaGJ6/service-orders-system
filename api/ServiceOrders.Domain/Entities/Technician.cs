using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceOrders.Domain.Entities
{
    public class Technician
    {
        public int Id { get; set; }

        /// <summary>
        /// Full name of the technician.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Technician's phone number.
        /// </summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Area of expertise
        /// </summary>
        public string Specialty { get; set; } = string.Empty;
    }
}
