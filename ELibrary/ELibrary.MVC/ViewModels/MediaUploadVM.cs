using ELibrary.MVC.Common;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ELibrary.MVC.ViewModels
{
    //[Bind("MediaFile, Description")]
    [Bind("MediaFiles, Description")]
    public class MediaUploadVM
    {
        //public IFormFile MediaFile { get; set; } = null!;

        public List<IFormFile> MediaFiles { get; set; } = new List<IFormFile>();

        [MaxLength(MaxLengthConfig.DESCRIPTION)]
        public string? Description { get; set; }
    }
}
