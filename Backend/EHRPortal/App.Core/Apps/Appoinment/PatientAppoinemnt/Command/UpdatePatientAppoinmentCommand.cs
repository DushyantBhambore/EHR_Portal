using App.Core.Dto;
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

namespace App.Core.Apps.Appoinment.PatientAppoinemnt.Command
{
    public class UpdatePatientAppoinmentCommand : IRequest<JSonModel>
    {
        public PatientAppoinmentDto patientAppoinmentDto { get; set; }
    }
    public class UpdatePatientAppoinmentCommandHandller : IRequestHandler<UpdatePatientAppoinmentCommand,JSonModel>
    {
        private readonly IAppDbContext _appDbContext;

        private readonly IEmailService _emailService;

        public UpdatePatientAppoinmentCommandHandller(IAppDbContext appDbContext, IEmailService emailService)
        {
            _appDbContext = appDbContext;
            _emailService = emailService;
        }

        public async Task<JSonModel> Handle(UpdatePatientAppoinmentCommand request, CancellationToken cancellationToken)
        {
            var checkappoinement = await _appDbContext.Set<Domain.Appoinment>()
               .FirstOrDefaultAsync(a => a.AppoinemntId == request.patientAppoinmentDto.AppoinemntId);

            if (checkappoinement == null)
            {
                return new JSonModel((int)HttpStatusCode.BadRequest, "Invalid Patient id", null);
            }


           checkappoinement.SpecialisationId = request.patientAppoinmentDto.SpecialisationId;
            checkappoinement.ProviderId = request.patientAppoinmentDto.ProviderId;
            checkappoinement.AppointmentDate = request.patientAppoinmentDto.AppointmentDate;
            checkappoinement.AppinementTime = request.patientAppoinmentDto.AppinementTime;
            checkappoinement.Chiefcomplaint = request.patientAppoinmentDto.Chiefcomplaint;
            var provideremail = await _appDbContext.Set<Domain.User>().
                FirstOrDefaultAsync(a => a.UserId == request.patientAppoinmentDto.ProviderId);
            var paientemail = await _appDbContext.Set<Domain.User>().
                FirstOrDefaultAsync(a => a.UserId == request.patientAppoinmentDto.PatientId);
            await _appDbContext.SaveChangesAsync(cancellationToken);
            await _emailService.SendEmailAsync(paientemail.Email, "Update Appoinmenr Details ", "Updated");
            await _emailService.SendEmailAsync(provideremail.Email, "Updated Appoinment Details", "Updated");
            return new JSonModel((int)HttpStatusCode.OK, "Appoinment is Updated ", checkappoinement);
        }
    }
}
