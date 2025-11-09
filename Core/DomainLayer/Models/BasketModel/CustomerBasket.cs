using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.BasketModel
{
    public class CustomerBasket 
    {
        public string Id { get; set; } //GUID ; Created Drom Client [Front-End]
        public ICollection<BasketItems> Items { get; set; }

    }
}
