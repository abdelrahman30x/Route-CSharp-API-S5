using AutoMapper;
using ECommerceG02.Abstractions.Services;
using ECommerceG02.Domian.Contacts.Repos;
using ECommerceG02.Domian.Contacts.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Services.Services
{
    public class ManagerServices(IMapper map, IUnitOfWork uow, IBasketRepository basketRepository) : IManagerServices
    {
        private readonly Lazy<IProductServices> LazyProduct_services = new Lazy<IProductServices>(() => new ProductServices(uow, map));
        public IProductServices ProductServices => LazyProduct_services.Value;


        private readonly Lazy<IBasketServices> LazyBasket_services = new Lazy<IBasketServices>(() => new BasketServices(basketRepository, map));
        public IBasketServices BasketServices => LazyBasket_services.Value;
    }
}
