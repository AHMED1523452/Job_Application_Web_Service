using AutoMapper;
using JobApplication.Application.Features.Candidate.DTOs;
using JobApplication.Domain.Entities;

namespace JobApplication.Application.Mapping
{
    public class CandidateProfile : Profile
    {
        public CandidateProfile()
        {
            CreateMap<Domain.Entities.CandidateProfile, CandidateResponseDTO>()
                .ForMember(dest => dest.Experiences, opt => opt.MapFrom(src => src.experiences))
                .ForMember(dest => dest.Educations, opt => opt.MapFrom(src => src.educations))
                .ForMember(dest => dest.Certifications, opt => opt.MapFrom(src => src.certifications))
                .ForMember(dest => dest.preference, opt => opt.MapFrom(src => src.Preference));

            // Reuse the update request validator for shared profile fields and child data.
            CreateMap<CreateCandidateRequestDTO, UpdateCandidateRequestDTO>()
                .ForMember(dest => dest.ProfileImageId, opt => opt.Ignore());

            CreateMap<CreateCandidateExperienceRequestDTO, UpdateCandidateExperienceRequestDTO>();
            CreateMap<CreateCandidateEducationRequestDTO, UpdateCandidateEducationRequestDTO>();
            CreateMap<CreateCandidateCertificationRequestDTO, UpdateCandidateCertificationRequestDTO>();

            CreateMap<CandidateSkill, CandidateSkillResponseDTO>();
            CreateMap<CandidateExperience, CandidateExperienceResponseDTO>();
            CreateMap<CandidateEducation, CandidateEducationResponseDTO>();
            CreateMap<CandidateCertification, CandidateCertificationResponseDTO>();
            CreateMap<CandidateCVs, CandidateCvResponseDTO>();
            CreateMap<CandidatePreference, CandidatePreferenceResponseDTO>();
        }
    }
}
