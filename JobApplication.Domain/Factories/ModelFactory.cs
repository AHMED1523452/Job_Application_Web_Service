using JobApplication.Domain.Entities;
using JobApplication.Domain.Enums;
using JobApplication.Domain.Exceptions;
using NetTopologySuite.Geometries;

namespace JobApplication.Domain.Factories;

public sealed class ModelFactory : IModelFactory
{
    private const decimal MinScore = 0m;
    private const decimal MaxScore = 100m;
    private const double MinMatchPercentage = 0d;
    private const double MaxMatchPercentage = 100d;

    public AtsAnalysis CreateAtsAnalysis(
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
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (jobApplicationId == Guid.Empty)
            errors[nameof(jobApplicationId)] = ["Job application id is required."];

        if (atsScore < MinScore || atsScore > MaxScore)
            errors[nameof(atsScore)] = [$"ATS score must be between {MinScore} and {MaxScore}."];

        if (requirementsScore < MinScore || requirementsScore > MaxScore)
            errors[nameof(requirementsScore)] = [$"Requirements score must be between {MinScore} and {MaxScore}."];

        if (finalScore < MinScore || finalScore > MaxScore)
            errors[nameof(finalScore)] = [$"Final score must be between {MinScore} and {MaxScore}."];

        if (totalRequirementsCount < 0)
            errors[nameof(totalRequirementsCount)] = ["Total requirements count cannot be negative."];

        if (matchedRequirementsCount < 0)
            errors[nameof(matchedRequirementsCount)] = ["Matched requirements count cannot be negative."];

        if (missingRequirementsCount < 0)
            errors[nameof(missingRequirementsCount)] = ["Missing requirements count cannot be negative."];

        if (matchedRequirementsCount + missingRequirementsCount != totalRequirementsCount)
            errors[nameof(totalRequirementsCount)] = ["Matched and missing requirements counts must add up to the total count."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new AtsAnalysis(
            jobApplicationId,
            atsScore,
            requirementsScore,
            finalScore,
            decision,
            totalRequirementsCount,
            matchedRequirementsCount,
            missingRequirementsCount,
            analyzedAtUtc == default ? DateTime.UtcNow : analyzedAtUtc,
            actor,
            ipAddress);
    }

    public CandidateView CreateCandidateView(Guid candidateProfileId, Guid? hrProfileId, DateTime viewedAt)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateView(candidateProfileId, hrProfileId, viewedAt == default ? DateTime.UtcNow : viewedAt);
    }

    public Interview CreateInterview(
        Guid jobApplicationId,
        Guid? interviewerHrProfileId,
        DateTime scheduledAt,
        int durationMinutes,
        InterviewType type,
        string? location,
        InterviewStatus status,
        string? notes,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (jobApplicationId == Guid.Empty)
            errors[nameof(jobApplicationId)] = ["Job application id is required."];

        if (scheduledAt == default)
            errors[nameof(scheduledAt)] = ["Scheduled time is required."];

        if (durationMinutes <= 0)
            errors[nameof(durationMinutes)] = ["Duration must be more than zero minutes."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new Interview(
            jobApplicationId,
            interviewerHrProfileId,
            scheduledAt,
            durationMinutes,
            type,
            location,
            status,
            notes,
            actor,
            ipAddress);
    }

    public JobCategory CreateJobCategory(string name, string description, string actor, string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(name))
            errors[nameof(name)] = ["Category name is required."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new JobCategory(name, description, actor, ipAddress);
    }

    public JobRecommendation CreateJobRecommendation(
        Guid jobId,
        Guid candidateProfileId,
        decimal matchScore,
        string? reason,
        DateTime createdAtUtc)
    {
        var errors = new Dictionary<string, string[]>();

        if (jobId == Guid.Empty)
            errors[nameof(jobId)] = ["Job id is required."];

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (matchScore < MinScore || matchScore > MaxScore)
            errors[nameof(matchScore)] = [$"Match score must be between {MinScore} and {MaxScore}."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new JobRecommendation(
            jobId,
            candidateProfileId,
            matchScore,
            reason,
            createdAtUtc == default ? DateTime.UtcNow : createdAtUtc);
    }

    public MatchingHistory CreateMatchingHistory(
        Guid candidateProfileId,
        Guid jobId,
        double matchScore,
        string algorithmVersion,
        string status,
        DateTime matchedAt)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (jobId == Guid.Empty)
            errors[nameof(jobId)] = ["Job id is required."];

        if (matchScore < MinMatchPercentage || matchScore > MaxMatchPercentage)
            errors[nameof(matchScore)] = [$"Match score must be between {MinMatchPercentage} and {MaxMatchPercentage}."];

        if (string.IsNullOrWhiteSpace(algorithmVersion))
            errors[nameof(algorithmVersion)] = ["Algorithm version is required."];

        if (string.IsNullOrWhiteSpace(status))
            errors[nameof(status)] = ["Status is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new MatchingHistory(
            candidateProfileId,
            jobId,
            matchScore,
            algorithmVersion,
            status,
            matchedAt == default ? DateTime.UtcNow : matchedAt);
    }

    public SearchHistory CreateSearchHistory(
        Guid? userId,
        string searchQuery,
        string? filtersJson,
        int resultsCount,
        DateTime searchedAt)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(searchQuery))
            errors[nameof(searchQuery)] = ["Search query is required."];

        if (resultsCount < 0)
            errors[nameof(resultsCount)] = ["Results count cannot be negative."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new SearchHistory(
            userId,
            searchQuery,
            filtersJson,
            resultsCount,
            searchedAt == default ? DateTime.UtcNow : searchedAt);
    }

    public Chat CreateChat(Guid candidateProfileId, Guid hrProfileId, Guid? jobApplicationId, DateTime? createdAt = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (hrProfileId == Guid.Empty)
            errors[nameof(hrProfileId)] = ["HR profile id is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new Chat(candidateProfileId, hrProfileId, jobApplicationId, createdAt ?? DateTime.UtcNow);
    }

    public IdempotencyRecord CreateIdempotencyRecord(string key, string requestHash, DateTime? createdAt = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(key))
            errors[nameof(key)] = ["Idempotency key is required."];

        if (string.IsNullOrWhiteSpace(requestHash))
            errors[nameof(requestHash)] = ["Request hash is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new IdempotencyRecord(key, requestHash, "Processing", createdAt ?? DateTime.UtcNow);
    }

    public ChatParticipant CreateChatParticipant(Chat chat, Guid userId, DateTime? joinedAtUtc = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (chat is null)
            errors[nameof(chat)] = ["Chat is required."];

        if (userId == Guid.Empty)
            errors[nameof(userId)] = ["User id is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new ChatParticipant(chat!, userId, joinedAtUtc ?? DateTime.UtcNow);
    }

    public Message CreateMessage(Guid chatId, Guid? senderId, string content, Guid? mediaFileId, DateTime? sentAt = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (chatId == Guid.Empty)
            errors[nameof(chatId)] = ["Chat id is required."];

        if (content is null)
            errors[nameof(content)] = ["Content is required."];

        if (string.IsNullOrWhiteSpace(content) && mediaFileId is null)
            errors[nameof(content)] = ["Provide message content, an attachment, or both."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new Message(chatId, senderId, content!, mediaFileId, sentAt ?? DateTime.UtcNow);
    }

    public Notification CreateNotification(Guid userId, NotificationType type, string title, string message, string actor)
    {
        var errors = new Dictionary<string, string[]>();

        if (userId == Guid.Empty)
            errors[nameof(userId)] = ["User id is required."];

        if (string.IsNullOrWhiteSpace(title))
            errors[nameof(title)] = ["Title is required."];

        if (string.IsNullOrWhiteSpace(message))
            errors[nameof(message)] = ["Message is required."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new Notification(userId, type, title, message, actor);
    }

    public EmailNotification CreateEmailNotification(
        Guid userId,
        long? notificationId,
        string recipientEmail,
        string subject,
        string body)
    {
        var errors = new Dictionary<string, string[]>();

        if (userId == Guid.Empty)
            errors[nameof(userId)] = ["User id is required."];

        if (string.IsNullOrWhiteSpace(recipientEmail))
            errors[nameof(recipientEmail)] = ["Recipient email is required."];

        if (string.IsNullOrWhiteSpace(subject))
            errors[nameof(subject)] = ["Subject is required."];

        if (body is null)
            errors[nameof(body)] = ["Body is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new EmailNotification(userId, notificationId, recipientEmail, subject, body!, EmailStatus.Pending);
    }

    public RefreshToken CreateRefreshToken(string tokenHash, DateTime expiresAt, Guid userId)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(tokenHash))
            errors[nameof(tokenHash)] = ["Token hash is required."];

        if (expiresAt <= DateTime.UtcNow)
            errors[nameof(expiresAt)] = ["Expiry time must be in the future."];

        if (userId == Guid.Empty)
            errors[nameof(userId)] = ["User id is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new RefreshToken(tokenHash, expiresAt, userId);
    }

    public VerificationCode CreateVerificationCode(
        Guid userId,
        string email,
        string codeHash,
        VerificationCodePurpose purpose,
        DateTime expiresAt,
        DateTime? createdAt = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (userId == Guid.Empty)
            errors[nameof(userId)] = ["User id is required."];

        if (string.IsNullOrWhiteSpace(email))
            errors[nameof(email)] = ["Email is required."];

        if (string.IsNullOrWhiteSpace(codeHash))
            errors[nameof(codeHash)] = ["Code hash is required."];

        if (expiresAt <= DateTime.UtcNow)
            errors[nameof(expiresAt)] = ["Expiry time must be in the future."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new VerificationCode(userId, email, codeHash, purpose, expiresAt, createdAt ?? DateTime.UtcNow);
    }

    public SavedJobs CreateSavedJob(Guid candidateProfileId, Guid jobId, string? notes = null, DateTime? savedAt = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (jobId == Guid.Empty)
            errors[nameof(jobId)] = ["Job id is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new SavedJobs(candidateProfileId, jobId, savedAt ?? DateTime.UtcNow, notes);
    }

    public JobView CreateJobView(
        Guid jobId,
        Guid? userId,
        string? ipAddress,
        string? userAgent,
        DateTime? viewedAt = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (jobId == Guid.Empty)
            errors[nameof(jobId)] = ["Job id is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new JobView(jobId, userId, viewedAt ?? DateTime.UtcNow, ipAddress, userAgent);
    }

    public SkillCategory CreateSkillCategory(string name, string? description, bool isActive = true, long id = 0)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(name))
            errors[nameof(name)] = ["Category name is required."];

        if (id < 0)
            errors[nameof(id)] = ["Id cannot be negative."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new SkillCategory(name, description, isActive, id);
    }

    public Skill CreateSkill(
        string name,
        string? description,
        long? skillCategoryId,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(name))
            errors[nameof(name)] = ["Skill name is required."];

        if (name?.Length > 100)
            errors[nameof(name)] = ["Skill name cannot exceed 100 characters."];

        if (description?.Length > 500)
            errors[nameof(description)] = ["Description cannot exceed 500 characters."];

        if (skillCategoryId is null or <= 0)
            errors[nameof(skillCategoryId)] = ["Skill category id is required."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new Skill(name!, description, skillCategoryId, actor, ipAddress);
    }

    public MediaFile CreateMediaFile(
        string fileName,
        string storagePath,
        string contentType,
        string fileExtension,
        long fileSize,
        string? fileHash,
        MediaType mediaType,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(fileName))
            errors[nameof(fileName)] = ["File name is required."];

        if (string.IsNullOrWhiteSpace(storagePath))
            errors[nameof(storagePath)] = ["Storage path is required."];

        if (string.IsNullOrWhiteSpace(contentType))
            errors[nameof(contentType)] = ["Content type is required."];

        if (fileSize <= 0)
            errors[nameof(fileSize)] = ["File size must be more than zero."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new MediaFile(
            Guid.NewGuid(),
            fileName,
            storagePath,
            contentType,
            fileExtension,
            fileSize,
            fileHash,
            mediaType,
            actor,
            ipAddress);
    }

    public CandidateCvExtraction CreateCandidateCvExtraction(Guid candidateCvId)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateCvId == Guid.Empty)
            errors[nameof(candidateCvId)] = ["Candidate CV id is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateCvExtraction(candidateCvId, CvExtractionStatus.Pending, null, null, null);
    }

    public CandidateCVs CreateCandidateCv(
        Guid candidateProfileId,
        string originalFileName,
        string storagePath,
        string contentType,
        long fileSize,
        string? fileHash)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (string.IsNullOrWhiteSpace(originalFileName))
            errors[nameof(originalFileName)] = ["File name is required."];

        if (string.IsNullOrWhiteSpace(storagePath))
            errors[nameof(storagePath)] = ["Storage path is required."];

        if (string.IsNullOrWhiteSpace(contentType))
            errors[nameof(contentType)] = ["Content type is required."];

        if (fileSize <= 0)
            errors[nameof(fileSize)] = ["File size must be more than zero."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateCVs(candidateProfileId, originalFileName, storagePath, contentType, fileSize, fileHash);
    }

    public JobRequirements CreateJobRequirement(
        Guid jobId,
        Guid? skillId,
        RequirementTypes requirementType,
        string name,
        string? description,
        bool isRequired,
        decimal weight,
        string? expectedValue,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (jobId == Guid.Empty)
            errors[nameof(jobId)] = ["Job id is required."];

        if (string.IsNullOrWhiteSpace(name))
            errors[nameof(name)] = ["Requirement name is required."];

        if (weight < 0m)
            errors[nameof(weight)] = ["Weight cannot be negative."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new JobRequirements(
            jobId,
            skillId,
            requirementType,
            name,
            description,
            isRequired,
            weight,
            expectedValue,
            actor,
            ipAddress);
    }

    public RequirementMatch CreateRequirementMatch(
        Guid atsAnalysisId,
        Guid jobRequirementId,
        MatchResult result,
        decimal score,
        string? evidence,
        string? reason,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (atsAnalysisId == Guid.Empty)
            errors[nameof(atsAnalysisId)] = ["ATS analysis id is required."];

        if (jobRequirementId == Guid.Empty)
            errors[nameof(jobRequirementId)] = ["Job requirement id is required."];

        if (score < MinScore || score > MaxScore)
            errors[nameof(score)] = [$"Score must be between {MinScore} and {MaxScore}."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new RequirementMatch(
            atsAnalysisId,
            jobRequirementId,
            result,
            score,
            evidence,
            reason,
            actor,
            ipAddress);
    }

    public HrProfile CreateHrProfile(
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
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (userId == Guid.Empty)
            errors[nameof(userId)] = ["User id is required."];

        if (string.IsNullOrWhiteSpace(name))
            errors[nameof(name)] = ["Name is required."];

        if (string.IsNullOrWhiteSpace(companyName))
            errors[nameof(companyName)] = ["Company name is required."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new HrProfile(
            userId,
            name,
            address,
            companyName,
            companyDescription,
            companyWebsite,
            companyIndustry,
            companySize,
            companyLocation,
            companyType,
            actor,
            ipAddress);
    }

    public SMSNotification CreateSmsNotification(
        Guid? userId,
        string phoneNumber,
        string message,
        SMSNotificationStatus status,
        string? provider,
        string? providerMessageId,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(phoneNumber))
            errors[nameof(phoneNumber)] = ["Phone number is required."];

        if (string.IsNullOrWhiteSpace(message))
            errors[nameof(message)] = ["Message is required."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new SMSNotification(
            userId,
            phoneNumber,
            message,
            status,
            provider,
            providerMessageId,
            actor,
            ipAddress);
    }

    public CandidateRecommendation CreateCandidateRecommendation(
        Guid jobId,
        Guid candidateProfileId,
        decimal matchScore,
        string? reason,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (jobId == Guid.Empty)
            errors[nameof(jobId)] = ["Job id is required."];

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (matchScore < MinScore || matchScore > MaxScore)
            errors[nameof(matchScore)] = [$"Match score must be between {MinScore} and {MaxScore}."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateRecommendation(jobId, candidateProfileId, matchScore, reason, actor, ipAddress);
    }

    public CandidatePreference CreateCandidatePreference(
        Guid candidateProfileId,
        decimal? minimumMatchScore,
        string? preferredLocation,
        bool remoteOnly,
        int? minimumYearsOfExperience,
        int? maximumYearsOfExperience,
        bool notificationEnabled,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (minimumMatchScore is < MinScore or > MaxScore)
            errors[nameof(minimumMatchScore)] = [$"Minimum match score must be between {MinScore} and {MaxScore}."];

        if (minimumYearsOfExperience < 0)
            errors[nameof(minimumYearsOfExperience)] = ["Minimum years of experience cannot be negative."];

        if (maximumYearsOfExperience < 0)
            errors[nameof(maximumYearsOfExperience)] = ["Maximum years of experience cannot be negative."];

        if (minimumYearsOfExperience > maximumYearsOfExperience)
            errors[nameof(maximumYearsOfExperience)] = ["Maximum years of experience cannot be less than the minimum."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidatePreference(
            candidateProfileId,
            minimumMatchScore,
            preferredLocation,
            remoteOnly,
            minimumYearsOfExperience,
            maximumYearsOfExperience,
            notificationEnabled,
            actor,
            ipAddress);
    }

    public CandidateSkill CreateCandidateSkill(
        Guid candidateProfileId,
        Guid skillId,
        SkillProficiencyLevel proficiencyLevel,
        int? yearsOfExperience,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (skillId == Guid.Empty)
            errors[nameof(skillId)] = ["Skill id is required."];

        if (yearsOfExperience < 0)
            errors[nameof(yearsOfExperience)] = ["Years of experience cannot be negative."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateSkill(candidateProfileId, skillId, proficiencyLevel, yearsOfExperience, actor, ipAddress);
    }

    public CandidateExperience CreateCandidateExperience(
        Guid candidateProfileId,
        string jobTitle,
        string companyName,
        string? location,
        DateOnly startDate,
        DateOnly? endDate,
        bool isCurrent,
        string? description,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (string.IsNullOrWhiteSpace(jobTitle))
            errors[nameof(jobTitle)] = ["Job title is required."];

        if (string.IsNullOrWhiteSpace(companyName))
            errors[nameof(companyName)] = ["Company name is required."];

        if (startDate == default)
            errors[nameof(startDate)] = ["Start date is required."];

        if (endDate.HasValue && endDate < startDate)
            errors[nameof(endDate)] = ["End date cannot be before the start date."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateExperience(
            candidateProfileId,
            jobTitle,
            companyName,
            location,
            startDate,
            endDate,
            isCurrent,
            description,
            actor,
            ipAddress);
    }

    public CandidateEducation CreateCandidateEducation(
        Guid candidateProfileId,
        string institutionName,
        string degree,
        string? fieldOfStudy,
        DateOnly startDate,
        DateOnly? endDate,
        string? gradeOrGpa,
        string? description,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (string.IsNullOrWhiteSpace(institutionName))
            errors[nameof(institutionName)] = ["Institution name is required."];

        if (string.IsNullOrWhiteSpace(degree))
            errors[nameof(degree)] = ["Degree is required."];

        if (startDate == default)
            errors[nameof(startDate)] = ["Start date is required."];

        if (endDate.HasValue && endDate < startDate)
            errors[nameof(endDate)] = ["End date cannot be before the start date."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateEducation(
            candidateProfileId,
            institutionName,
            degree,
            fieldOfStudy,
            startDate,
            endDate,
            gradeOrGpa,
            description,
            actor,
            ipAddress);
    }

    public CandidateCertification CreateCandidateCertification(
        Guid candidateProfileId,
        string name,
        string issuingOrganization,
        DateOnly issueDate,
        DateOnly? expirationDate,
        string? credentialId,
        string? credentialUrl,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (string.IsNullOrWhiteSpace(name))
            errors[nameof(name)] = ["Certification name is required."];

        if (string.IsNullOrWhiteSpace(issuingOrganization))
            errors[nameof(issuingOrganization)] = ["Issuing organization is required."];

        if (issueDate == default)
            errors[nameof(issueDate)] = ["Issue date is required."];

        if (expirationDate.HasValue && expirationDate < issueDate)
            errors[nameof(expirationDate)] = ["Expiration date cannot be before the issue date."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateCertification(
            candidateProfileId,
            name,
            issuingOrganization,
            issueDate,
            expirationDate,
            credentialId,
            credentialUrl,
            actor,
            ipAddress);
    }

    public CandidateProfile CreateCandidateProfile(
        Guid userId,
        string? title,
        string? description,
        int? yearsOfExperience,
        string? location,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (userId == Guid.Empty)
            errors[nameof(userId)] = ["User id is required."];

        if (yearsOfExperience < 0)
            errors[nameof(yearsOfExperience)] = ["Years of experience cannot be negative."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new CandidateProfile(userId, title, description, yearsOfExperience, location, actor, ipAddress);
    }

    public Jobs CreateJob(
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
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (hrProfile is null)
            errors[nameof(hrProfile)] = ["Recruiter profile is required."];

        if (jobCategory is null)
            errors[nameof(jobCategory)] = ["Job category is required."];

        if (string.IsNullOrWhiteSpace(title))
            errors[nameof(title)] = ["Title is required."];

        if (title?.Length > 100)
            errors[nameof(title)] = ["Title cannot exceed 100 characters."];

        if (location is null)
            errors[nameof(location)] = ["Location is required."];

        if (latitude is < -90d or > 90d)
            errors[nameof(latitude)] = ["Latitude must be between -90 and 90."];

        if (longitude is < -180d or > 180d)
            errors[nameof(longitude)] = ["Longitude must be between -180 and 180."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new Jobs(
            hrProfile,
            jobCategory,
            title!,
            description,
            address,
            location!,
            latitude,
            longitude,
            locationPoint,
            applicationDeadlineUtc,
            employmentType,
            jobStatus,
            actor,
            ipAddress);
    }

    public JobApplications CreateJobApplication(
        Guid jobId,
        Guid candidateProfileId,
        Guid candidateCvId,
        string? coverLetter,
        JobApplicationStatus status,
        DateTime appliedAtUtc,
        string actor,
        string? ipAddress = null)
    {
        var errors = new Dictionary<string, string[]>();

        if (jobId == Guid.Empty)
            errors[nameof(jobId)] = ["Job id is required."];

        if (candidateProfileId == Guid.Empty)
            errors[nameof(candidateProfileId)] = ["Candidate profile id is required."];

        if (candidateCvId == Guid.Empty)
            errors[nameof(candidateCvId)] = ["Candidate CV id is required."];

        if (appliedAtUtc == default)
            errors[nameof(appliedAtUtc)] = ["Applied time is required."];

        if (string.IsNullOrWhiteSpace(actor))
            errors[nameof(actor)] = ["Actor is required."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);

        return new JobApplications(
            jobId,
            candidateProfileId,
            candidateCvId,
            coverLetter,
            status,
            appliedAtUtc,
            actor,
            ipAddress);
    }
}
