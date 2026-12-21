namespace JobApplication.Application.Common.Models;

public sealed class ModelConstants
{
    public static class Common
    {
        public const int CreatedByMaxLength = 100;
        public const int IpAddressMaxLength = 45;
        public const int ScorePrecision = 18;
        public const int ScoreScale = 2;
    }

    public static class Jobs
    {
        public const int TitleMaxLength = 100;
        public const int DescriptionMaxLength = 4000;
        public const int AddressMaxLength = 250;
        public const int LocationMaxLength = 250;
        public const int EmploymentTypeMaxLength = 50;
        public const int JobStatusMaxLength = 50;
    }

    public static class JobApplications
    {
        public const int RejectionReasonMaxLength = 1000;
        public const int CoverLetterMaxLength = 4000;
    }

    public static class CandidateProfiles
    {
        public const int TitleMaxLength = 150;
        public const int DescriptionMaxLength = 4000;
        public const int LocationMaxLength = 250;
        public const int YearsOfExperienceMax = 60;
    }

    public static class CandidateCvs
    {
        public const int OriginalFileNameMaxLength = 260;
        public const int StoragePathMaxLength = 500;
        public const int ContentTypeMaxLength = 100;
        public const int FileHashMaxLength = 64;
    }

    public static class CandidateCvExtractions
    {
        public const int ErrorMessageMaxLength = 2000;
    }

    public static class CandidateSkills
    {
        public const int IdMaxLength = 200;
        public const int YearsOfExperienceMax = 60;
    }

    public static class CandidatePreferences
    {
        public const int PreferredLocationMaxLength = 250;
        public const int YearsOfExperienceMax = 60;
    }

    public static class CandidateExperiences
    {
        public const int JobTitleMaxLength = 150;
        public const int CompanyNameMaxLength = 150;
        public const int LocationMaxLength = 250;
        public const int DescriptionMaxLength = 2000;
    }

    public static class CandidateEducations
    {
        public const int InstitutionNameMaxLength = 200;
        public const int DegreeMaxLength = 150;
        public const int FieldOfStudyMaxLength = 150;
        public const int GradeOrGpaMaxLength = 20;
        public const int DescriptionMaxLength = 2000;
    }

    public static class CandidateCertifications
    {
        public const int NameMaxLength = 150;
        public const int IssuingOrganizationMaxLength = 200;
        public const int CredentialIdMaxLength = 100;
        public const int CredentialUrlMaxLength = 500;
    }

    public static class CandidateRecommendations
    {
        public const int ReasonMaxLength = 1000;
    }

    public static class JobRecommendations
    {
        public const int ReasonMaxLength = 1000;
    }

    public static class SavedJobs
    {
        public const int NotesMaxLength = 1000;
    }

    public static class JobViews
    {
        public const int UserAgentMaxLength = 512;
    }

    public static class HrProfiles
    {
        public const int NameMaxLength = 100;
        public const int AddressMaxLength = 250;
        public const int CompanyNameMaxLength = 200;
        public const int CompanyDescriptionMaxLength = 4000;
        public const int CompanyWebsiteMaxLength = 300;
        public const int CompanyLogoPathMaxLength = 500;
        public const int CompanyIndustryMaxLength = 100;
        public const int CompanySizeMaxLength = 50;
        public const int CompanyLocationMaxLength = 250;
        public const int CompanyTypeMaxLength = 50;
    }

    public static class JobCategories
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 500;
    }

    public static class JobRequirements
    {
        public const int NameMaxLength = 150;
        public const int DescriptionMaxLength = 1000;
        public const int ExpectedValueMaxLength = 250;
    }

    public static class RequirementMatches
    {
        public const int EvidenceMaxLength = 1000;
        public const int ReasonMaxLength = 1000;
    }

    public static class Skills
    {
        public const int NameMaxLength = 100;
        public const int NormalizedNameMaxLength = 100;
        public const int DescriptionMaxLength = 500;
    }

    public static class SkillCategories
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 500;
    }

    public static class Messages
    {
        public const int ContentMaxLength = 4000;
    }

    public static class MediaFiles
    {
        public const int FileNameMaxLength = 260;
        public const int StoragePathMaxLength = 500;
        public const int ContentTypeMaxLength = 100;
        public const int FileExtensionMaxLength = 20;
        public const int FileHashMaxLength = 64;
    }

    public static class Notifications
    {
        public const int TitleMaxLength = 200;
        public const int MessageMaxLength = 2000;
    }

    public static class EmailNotifications
    {
        public const int RecipientEmailMaxLength = 256;
        public const int SubjectMaxLength = 300;
        public const int BodyMaxLength = 4000;
        public const int ErrorMessageMaxLength = 2000;
    }

    public static class SmsNotifications
    {
        public const int PhoneNumberMaxLength = 20;
        public const int MessageMaxLength = 1000;
        public const int ProviderMaxLength = 50;
        public const int ProviderMessageIdMaxLength = 100;
    }

    public static class Interviews
    {
        public const int LocationMaxLength = 250;
        public const int NotesMaxLength = 2000;
    }

    public static class MatchingHistories
    {
        public const int AlgorithmVersionMaxLength = 50;
        public const int StatusMaxLength = 50;
    }

    public static class SearchHistories
    {
        public const int SearchQueryMaxLength = 500;
        public const int FiltersJsonMaxLength = 4000;
    }

    public static class RefreshTokens
    {
        public const int TokenHashMaxLength = 256;
    }

    public static class VerificationCodes
    {
        public const int EmailMaxLength = 256;
        public const int CodeHashMaxLength = 256;
    }

    public static class IdempotencyRecords
    {
        public const int KeyMaxLength = 128;
        public const int RequestHashMaxLength = 128;
        public const int StatusMaxLength = 20;
        public const int ResponseBodyMaxLength = 4000;
    }
}
