using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceOrders.Domain.Entities
{
    public class Client
    {
        public int Id { get; set; }

        /// <summary>
        /// Full name of the client.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Unique document number.
        /// </summary>
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary>
        /// Physical address of the client.
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Contact phone number.
        /// </summary>
        public string Phone { get; set; } = string.Empty;
    }
}
