using App.Core.Interface;
using Domain.ResponseModel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Apps.Appoinment.PatientAppoinemnt.Query
{
    public class GetAllPatientQuery : IRequest<JSonModel>
    {

    }
    public class GetAllPatientQueryHandller : IRequestHandler<GetAllPatientQuery, JSonModel>
    {
        private readonly IAppDbContext _appDbContext;
        public GetAllPatientQueryHandller(IAppDbContext appDbContext)
        {   
            _appDbContext = appDbContext;
        }
        public async Task<JSonModel> Handle(GetAllPatientQuery request, CancellationToken cancellationToken)
        {
            var list = await _appDbContext.Set<Domain.User>().Where(a => a.UserTypeId == 2 && a.IsActive == true).ToListAsync();
            return new JSonModel((int)HttpStatusCode.OK, "All Patient", list);
        }
    }
}
