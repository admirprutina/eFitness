using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Shop.ProductImages.Commands.Delete
{
    public sealed class DeleteProductImageCommand : IRequest
    {
        public int ProductId { get; set; }
        public int ImageId { get; set; }
    }
}

    

