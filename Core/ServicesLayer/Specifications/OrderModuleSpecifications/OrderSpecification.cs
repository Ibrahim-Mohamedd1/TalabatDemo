using DomainLayer.Models.OrderModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Specifications.OrderModuleSpecifications
{
    public class OrderSpecification : BaseSpecifications<Order,Guid>
    {
        //Get All By Email : o=>o.Email == ClaimsEmail
        public OrderSpecification(string email) : base(o=>o.UserEmail == email)
        {
            
            AddOrederByDescending(o => o.OrderDate);
        }


        //Get By Id
        public OrderSpecification(Guid id) : base(o=>o.Id==id)
        {
            AddInclude(o => o.DeliveryMethod);
            AddInclude(o => o.Items);
        }
    }
}
