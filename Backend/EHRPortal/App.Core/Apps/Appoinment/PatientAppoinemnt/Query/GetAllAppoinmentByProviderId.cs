using App.Core.Interface;
using Domain.ResponseModel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace App.Core.Apps.Appoinment.PatientAppoinemnt.Query
{
    public class GetAllAppoinmentByProviderId : IRequest<JSonModel>
    {
        public int id { get; set; }
    }
    public class GetAllAppoinmentByProviderIdHandller : IRequestHandler<GetAllAppoinmentByProviderId, JSonModel>
    {
        private readonly IAppDbContext _appDbContext;

        public GetAllAppoinmentByProviderIdHandller(IAppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<JSonModel> Handle(GetAllAppoinmentByProviderId request, CancellationToken cancellationToken)
        {
            var cheeckdid =  _appDbContext.Set<Domain.Appoinment>().Any(a => a.ProviderId == request.id);

            if(cheeckdid)
            {
                var patientAppointments = await _appDbContext.Set<Domain.Appoinment>()
         .Where(a => a.ProviderId == request.id && a.AppointmentDate.Date == DateTime.UtcNow.Date)
                .ToListAsync();

                return new JSonModel((int)HttpStatusCode.OK, "Get All Patient Appointments", patientAppointments);
            }

                return new JSonModel((int)HttpStatusCode.BadRequest, "Get All Patient Appointments", null);
            

        }
    }
}
