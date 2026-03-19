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
    public class CreateProviderAppoinmentCommand : IRequest<JSonModel>
    {
        public ProviderAppoinmentDto   providerAppoinmentDto { get; set; }
    }
    public class CreateProviderAppoinmentCommandHandller : IRequestHandler<CreateProviderAppoinmentCommand,JSonModel>
    {
        private readonly IAppDbContext _appDbContext;

        private readonly IEmailService _emailService;

        public CreateProviderAppoinmentCommandHandller(IAppDbContext appDbContext, IEmailService emailService)
        {
            _appDbContext = appDbContext;
            _emailService = emailService;
        }

        public async Task<JSonModel> Handle(CreateProviderAppoinmentCommand request, CancellationToken cancellationToken)
        {


            var checkappoinement = await _appDbContext.Set<Domain.Appoinment>()
                .FirstOrDefaultAsync(a => a.AppoinemntId == request.providerAppoinmentDto.AppoinemntId);

            if (checkappoinement == null)
            {
                return new JSonModel((int)HttpStatusCode.BadRequest, "No Appoinment is Found ", null);

            }
            checkappoinement.AppointmentDate = request.providerAppoinmentDto.AppointmentDate;
            checkappoinement.AppinementTime = request.providerAppoinmentDto.AppinementTime;
            checkappoinement.Chiefcomplaint = request.providerAppoinmentDto.Chiefcomplaint;
            await _appDbContext.SaveChangesAsync();
            var charges = await _appDbContext.Set<Domain.User>()
                .FirstOrDefaultAsync(a => a.UserId == request.providerAppoinmentDto.ProviderId);
            var patientemail = await _appDbContext.Set<Domain.User>().
                FirstOrDefaultAsync(a => a.UserId == request.providerAppoinmentDto.PatientId);

            _emailService.SendEmailAsync(charges.Email, "Appoinment is Schedule By Provider", "Appoiment is Schedule Check");
            _emailService.SendEmailAsync(patientemail.Email, "Appoinment is Schedule By Provider", "Appoiment is Schedule Check");

            return new JSonModel((int)HttpStatusCode.OK, "New Appoinment Created", checkappoinement);
        }
    }
}
