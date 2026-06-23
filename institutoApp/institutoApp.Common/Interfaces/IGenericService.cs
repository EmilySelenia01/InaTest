using institutoApp.Common.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Interfaces
{
    public interface IGenericService<SResponse, SCreate, SUpdate> {

        Task<Ressponse<List<SResponse>>> getAllAsync();
        Task<Ressponse<SResponse>> getByIdAsync(int id);
        Task<Ressponse<SResponse>> CreateAsync(SCreate entity);
        Task<Ressponse<SResponse>> UpdateAsync(SUpdate entity);
        Task<Ressponse<bool>> DeleteAsync(int id);


    }//end INTERFACE

}//end NAMESPACE
