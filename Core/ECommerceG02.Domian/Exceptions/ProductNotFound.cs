using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Domian.Exceptions
{
    public sealed class ProductNotFound(int id): NotFoundException($"Product with id {id} not found.")
    {
    }
}
