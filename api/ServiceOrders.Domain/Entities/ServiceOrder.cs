using ServiceOrders.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceOrders.Domain.Entities
{
    public class ServiceOrder
    {
        public int Id { get; set; }

        /// <summary>
        /// Creation date of the service order.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Current status of the service order.
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// Short description of the issue or maintenance work.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key to the assigned technician.
        /// </summary>
        public int TechnicianId { get; set; }

        /// <summary>
        /// Foreign key to the client associated with this order.
        /// </summary>
        public int ClientId { get; set; }

        // Navigation properties
        public virtual Technician? Technician { get; set; }
        public virtual Client? Client { get; set; }
    }
}
