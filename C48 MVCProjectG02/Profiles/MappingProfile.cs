using AutoMapper;
using C48_MVCProjectG02.Entities;
using C48_MVCProjectG02.ViewModels.Members;
using C48_MVCProjectG02.ViewModels.MemberShips;

namespace C48_MVCProjectG02.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberships();
        }

        private void MapMember()
        {
            // From Member To MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            // From Member To MemberDeatilsViewModel
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuldingNumber}-{s.Address.Street}-{s.Address.City}")).
               ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => s.MemberSubscriptions.Any()
               ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(s => s.MemberSubscriptions.Any()
               ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(d=>d.MembershipStatus,o=>o.Ignore());

            //From CreateMemberViewModel To Member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuldingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Member,UpdateMemberViewModel>()
                .ForMember(d=>d.BuildingNumber,o=>o.MapFrom(s=>s.Address.BuldingNumber))
                .ForMember(d=>d.Street,o=>o.MapFrom(s=>s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
            // From UpdateMemberViewModel To Member
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D=>D.Name,O=>O.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuldingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });

        }
        private void MapMemberships()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
