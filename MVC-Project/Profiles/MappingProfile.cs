using AutoMapper;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.ViewModels.Members;
using MVC_Project.ViewModels.Memberships;
using MVC_Project.ViewModels.Plans;
using MVC_Project.ViewModels.Sessions;
using MVC_Project.ViewModels.Trainers;

namespace MVC_Project.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Oraganize rules for mapping
            MapPlan();
            MapMember();
            MapTrainer();
            MapMembership();
            MapSession();
        }

        //Automapper maps properties with matching names automatically
        private void MapPlan()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName,
                    options => options.MapFrom(src => src.Name));

            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Id, options => options.Ignore())
                .ForMember(dest => dest.Name, options => options.Ignore())
                .ForMember(dest => dest.IsActive, options => options.Ignore())
                .ForMember(dest => dest.CreatedAt, options => options.Ignore())
                .ForMember(dest => dest.UpdatedAt, options => options.Ignore())
                .ForMember(dest => dest.PlanSubscriptions, options => options.Ignore());
        }

        private void MapMember()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Photo, options => options.Ignore())
                .ForMember(dest => dest.DateOfBirth,
                 options => options.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Address,
                 options => options.MapFrom(src => new Address
                 {
                      BuildingNumber = src.BuildingNumber,
                      City = src.City,
                      Street = src.Street
                 }));

            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                options => options.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender,
                options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth,
                options => options.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address,
                options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.PlanName,
                options => options.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate,
                options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate,
                options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus, options => options.Ignore());

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.Photo, options => options.Ignore())
                .ForMember(dest => dest.CurrentPhotoFileName, options => options.MapFrom(src => src.Photo))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                     dest.Address.City = src.City;
                     dest.Address.BuildingNumber = src.BuildingNumber;
                     dest.Address.Street = src.Street;
                     dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapTrainer()
        {
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.DateOfBirth,
                    options => options.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Specialties,
                    options => options.MapFrom(src => src.Specialty))
                .ForMember(dest => dest.Address,
                    options => options.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    }));

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender,
                    options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialty,
                    options => options.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address,
                    options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .IncludeBase<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.DateOfBirth,
                    options => options.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address,
                    options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.HireDate,
                    options => options.MapFrom(src => src.HireDate.ToShortDateString()))
                .ForMember(dest => dest.SessionsCount,
                    options => options.MapFrom(src => src.Sessions.Count));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.Specialty,
                    options => options.MapFrom(src => src.Specialties))
                .ForMember(dest => dest.BuildingNumber,
                    options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City,
                    options => options.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street,
                    options => options.MapFrom(src => src.Address.Street));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .ForMember(dest => dest.DateOfBirth, options => options.Ignore())
                .ForMember(dest => dest.Gender, options => options.Ignore())
                .ForMember(dest => dest.HireDate, options => options.Ignore())
                .ForMember(dest => dest.Sessions, options => options.Ignore())
                .ForMember(dest => dest.Address, options => options.Ignore())
                .ForMember(dest => dest.CreatedAt, options => options.Ignore())
                .ForMember(dest => dest.UpdatedAt, options => options.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Specialties = src.Specialty;
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                });
        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.Plan.Name));
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));

            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Trainer, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<Session, UpdateSessionViewModel>();

            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Capacity, opt => opt.Ignore())
                .ForMember(dest => dest.Trainer, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
        }
    }
}
