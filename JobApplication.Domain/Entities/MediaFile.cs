using JobApplication.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class MediaFile : baseClass
    {
        private MediaFile()
        {
        }

        internal MediaFile(
            Guid mediaFileId,
            string fileName,
            string storagePath,
            string contentType,
            string fileExtension,
            long fileSize,
            string? fileHash,
            MediaType mediaType,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            MediaFileID = mediaFileId;
            FileName = fileName;
            StoragePath = storagePath;
            ContentType = contentType;
            FileExtension = fileExtension;
            FileSize = fileSize;
            FileHash = fileHash;
            MediaType = mediaType;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid MediaFileID { get; private set; }

        public string FileName { get; private set; } = null!;

        public string StoragePath { get; private set; } = null!;

        public string ContentType { get; private set; } = null!;

        public string FileExtension { get; private set; } = null!;

        public long FileSize { get; private set; }

        public string? FileHash { get; private set; }

        public MediaType MediaType { get; private set; }
    }
}
