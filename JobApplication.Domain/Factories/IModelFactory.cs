using JobApplication.Domain.Entities;
using JobApplication.Domain.Enums;
using NetTopologySuite.Geometries;

namespace JobApplication.Domain.Factories;

public interface IModelFactory
{
    AtsAnalysis CreateAtsAnalysis(
        Guid jobApplicationId,
        decimal atsScore,
        decimal requirementsScore,
        decimal finalScore,
        AtsDescision decision,
        int totalRequirementsCount,
        int matchedRequirementsCount,
        int missingRequirementsCount,
        DateTime analyzedAtUtc,
        string actor,
        string? ipAddress = null);

    CandidateView CreateCandidateView(Guid candidateProfileId, Guid? hrProfileId, DateTime viewedAt);

    Interview CreateInterview(
        Guid jobApplicationId,
        Guid? interviewerHrProfileId,
        DateTime scheduledAt,
        int durationMinutes,
        InterviewType type,
        string? location,
        InterviewStatus status,
        string? notes,
        string actor,
        string? ipAddress = null);

    JobCategory CreateJobCategory(string name, string description, string actor, string? ipAddress = null);

    JobRecommendation CreateJobRecommendation(
        Guid jobId,
        Guid candidateProfileId,
        decimal matchScore,
        string? reason,
        DateTime createdAtUtc);

    MatchingHistory CreateMatchingHistory(
        Guid candidateProfileId,
        Guid jobId,
        double matchScore,
        string algorithmVersion,
        string status,
        DateTime matchedAt);

    SearchHistory CreateSearchHistory(
        Guid? userId,
        string searchQuery,
        string? filtersJson,
        int resultsCount,
        DateTime searchedAt);

    Chat CreateChat(Guid candidateProfileId, Guid hrProfileId, Guid? jobApplicationId, DateTime? createdAt = null);

    IdempotencyRecord CreateIdempotencyRecord(string key, string requestHash, DateTime? createdAt = null);

    ChatParticipant CreateChatParticipant(Chat chat, Guid userId, DateTime? joinedAtUtc = null);

    Message CreateMessage(Guid chatId, Guid? senderId, string content, Guid? mediaFileId, DateTime? sentAt = null);

    Notification CreateNotification(Guid userId, NotificationType type, string title, string message, string actor);

    EmailNotification CreateEmailNotification(
        Guid userId,
        long? notificationId,
        string recipientEmail,
        string subject,
        string body);

    RefreshToken CreateRefreshToken(string tokenHash, DateTime expiresAt, Guid userId);

    VerificationCode CreateVerificationCode(
        Guid userId,
        string email,
        string codeHash,
        VerificationCodePurpose purpose,
        DateTime expiresAt,
        DateTime? createdAt = null);

    SavedJobs CreateSavedJob(Guid candidateProfileId, Guid jobId, string? notes = null, DateTime? savedAt = null);

    JobView CreateJobView(
        Guid jobId,
        Guid? userId,
        string? ipAddress,
        string? userAgent,
        DateTime? viewedAt = null);

    SkillCategory CreateSkillCategory(string name, string? description, bool isActive = true, long id = 0);

    Skill CreateSkill(
        string name,
        string? description,
        long? skillCategoryId,
        string actor,
        string? ipAddress = null);

    MediaFile CreateMediaFile(
        string fileName,
        string storagePath,
        string contentType,
        string fileExtension,
        long fileSize,
        string? fileHash,
        MediaType mediaType,
        string actor,
        string? ipAddress = null);

    CandidateCvExtraction CreateCandidateCvExtraction(Guid candidateCvId);

    CandidateCVs CreateCandidateCv(
        Guid candidateProfileId,
        string originalFileName,
        string storagePath,
        string contentType,
        long fileSize,
        string? fileHash);

    JobRequirements CreateJobRequirement(
        Guid jobId,
        Guid? skillId,
        RequirementTypes requirementType,
        string name,
        string? description,
        bool isRequired,
        decimal weight,
        string? expectedValue,
        string actor,
        string? ipAddress = null);

    RequirementMatch CreateRequirementMatch(
        Guid atsAnalysisId,
        Guid jobRequirementId,
        MatchResult result,
        decimal score,
        string? evidence,
        string? reason,
        string actor,
        string? ipAddress = null);

    HrProfile CreateHrProfile(
        Guid userId,
        string name,
        string? address,
        string companyName,
        string? companyDescription,
        string? companyWebsite,
        string? companyIndustry,
        string? companySize,
        string? companyLocation,
        string? companyType,
        string actor,
        string? ipAddress = null);

    SMSNotification CreateSmsNotification(
        Guid? userId,
        string phoneNumber,
        string message,
        SMSNotificationStatus status,
        string? provider,
        string? providerMessageId,
        string actor,
        string? ipAddress = null);

    CandidateRecommendation CreateCandidateRecommendation(
        Guid jobId,
        Guid candidateProfileId,
        decimal matchScore,
        string? reason,
        string actor,
        string? ipAddress = null);

    CandidatePreference CreateCandidatePreference(
        Guid candidateProfileId,
        decimal? minimumMatchScore,
        string? preferredLocation,
        bool remoteOnly,
        int? minimumYearsOfExperience,
        int? maximumYearsOfExperience,
        bool notificationEnabled,
        string actor,
        string? ipAddress = null);

    CandidateSkill CreateCandidateSkill(
        Guid candidateProfileId,
        Guid skillId,
        SkillProficiencyLevel proficiencyLevel,
        int? yearsOfExperience,
        string actor,
        string? ipAddress = null);

    CandidateExperience CreateCandidateExperience(
        Guid candidateProfileId,
        string jobTitle,
        string companyName,
        string? location,
        DateOnly startDate,
        DateOnly? endDate,
        bool isCurrent,
        string? description,
        string actor,
        string? ipAddress = null);

    CandidateEducation CreateCandidateEducation(
        Guid candidateProfileId,
        string institutionName,
        string degree,
        string? fieldOfStudy,
        DateOnly startDate,
        DateOnly? endDate,
        string? gradeOrGpa,
        string? description,
        string actor,
        string? ipAddress = null);

    CandidateCertification CreateCandidateCertification(
        Guid candidateProfileId,
        string name,
        string issuingOrganization,
        DateOnly issueDate,
        DateOnly? expirationDate,
        string? credentialId,
        string? credentialUrl,
        string actor,
        string? ipAddress = null);

    CandidateProfile CreateCandidateProfile(
        Guid userId,
        string? title,
        string? description,
        int? yearsOfExperience,
        string? location,
        string actor,
        string? ipAddress = null);

    Jobs CreateJob(
        HrProfile hrProfile,
        JobCategory jobCategory,
        string title,
        string? description,
        string? address,
        string location,
        double? latitude,
        double? longitude,
        Point? locationPoint,
        DateTime? applicationDeadlineUtc,
        EmploymentType employmentType,
        JobStatus jobStatus,
        string actor,
        string? ipAddress = null);

    JobApplications CreateJobApplication(
        Guid jobId,
        Guid candidateProfileId,
        Guid candidateCvId,
        string? coverLetter,
        JobApplicationStatus status,
        DateTime appliedAtUtc,
        string actor,
        string? ipAddress = null);
}
