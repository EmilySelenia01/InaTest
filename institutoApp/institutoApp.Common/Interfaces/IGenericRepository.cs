using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Interfaces
{
    public interface IGenericRepository<R> {

        Task<List<R>> getAllAsync();

        Task<R> getByIdAsync(int id);

        Task<R> CreateAsync(R entity);

        Task<R> UpdateAsync(R entity);

        Task<bool> DeleteAsync(int id);

    }//end INTERFACE

}//end NAMESPACE