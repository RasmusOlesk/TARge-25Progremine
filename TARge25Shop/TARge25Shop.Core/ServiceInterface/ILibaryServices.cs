using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;

namespace TARge25Shop.Core.ServiceInterface
{
    public interface ILibaryServices
    {
        Task<Libary> Create(LibaryDto dto);
        Task<Libary> Update(LibaryDto dto);
        Task<Libary> DetailAsync(Guid id);
        Task<Libary> Delete(Guid id);
    }
}
