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

namespace App.Core.Apps.Appoinment.ProviderApooinment.Command
{
    public class AddSoapNotesCommand : IRequest<JSonModel>
    {
        public SoapNotesDto SoapNotesDto { get; set; }
    }
    public class AddSoapNotesCommandHandller : IRequestHandler<AddSoapNotesCommand, JSonModel>
    {
        private readonly IAppDbContext _appDbContext;

        private readonly IEmailService _emailService;

        public AddSoapNotesCommandHandller(IAppDbContext appDbContext, IEmailService emailService)
        {
            _appDbContext = appDbContext;
            _emailService = emailService;
        }

        public async  Task<JSonModel> Handle(AddSoapNotesCommand request, CancellationToken cancellationToken)
        {

            var checkappoinement = await _appDbContext.Set<Domain.SOAPNotes>()
              .FirstOrDefaultAsync(a => a.SoapNotesId
              == request.SoapNotesDto.SoapNotesId);

            if (checkappoinement != null)
            {


            }

            var addsoapnotes = new Domain.SOAPNotes
            {
                SoapNotesId = request.SoapNotesDto.SoapNotesId,
                AppoinmentId = request.SoapNotesDto.AppoinmentId,
                assessment = request.SoapNotesDto.assessment,
                objective = request.SoapNotesDto.objective,
                subjective = request.SoapNotesDto.subjective,
                plan = request.SoapNotesDto.plan,
            };

            var appoinmentstatus = await _appDbContext.Set<Domain.Appoinment>()
                .FirstOrDefaultAsync(a => a.AppoinemntId == request.SoapNotesDto.AppoinmentId);


            if(appoinmentstatus is not null)
            {
                appoinmentstatus.AppointmentStatus = "Completed";
                await _appDbContext.SaveChangesAsync(cancellationToken);
            }

            var provideremail = await _appDbContext.Set<Domain.User>().FirstOrDefaultAsync(a => a.UserId == appoinmentstatus.ProviderId);

            var paatientemail = await _appDbContext.Set<Domain.User>().FirstOrDefaultAsync(a => a.UserId == appoinmentstatus.PatientId);


            _emailService.SendEmailAsync(paatientemail.Email, "Appoiment is Completed ", "Appoinment Completed");
            _emailService.SendEmailAsync(paatientemail.Email, "Appoinment is Completed", "Appoinment Completed ");
           


            return new JSonModel((int)HttpStatusCode.OK, "New Appoinment Created", addsoapnotes);
        }
    }
}
    