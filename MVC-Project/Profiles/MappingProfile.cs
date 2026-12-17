using AutoMapper;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.ViewModels.Members;
using MVC_Project.ViewModels.Plans;

namespace MVC_Project.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Oraganize rules for mapping
            MapMember();
            MapPlan();
        }

        //Automapper maps properties with matching names automatically
        private void MapMember()
        {
            CreateMap<CreateMemberViewModel, Member>()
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

            CreateMap<CreateMemberViewModel, Member>()
    .ForMember(dest => dest.Address,
    options => options.MapFrom(src => new Address
    {
        BuildingNumber = src.BuildingNumber,
        City = src.City,
        Street = src.Street
    }));
        }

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
    }
}