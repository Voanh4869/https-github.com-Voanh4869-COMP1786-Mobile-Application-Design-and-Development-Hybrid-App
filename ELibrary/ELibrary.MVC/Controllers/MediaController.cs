using ELibrary.MVC.Common;
using ELibrary.MVC.Data;
using ELibrary.MVC.Data.Entities;
using ELibrary.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SQLitePCL;

namespace ELibrary.MVC.Controllers
{
    [Authorize]
    public class MediaController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ELibraryDbContext _dbContext;
        public MediaController(IWebHostEnvironment environment, ELibraryDbContext dbContext)
        {
            _environment = environment;
            _dbContext = dbContext;
        }


        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(MediaUploadVM mediaUploadVM)
        {
            if(ModelState.IsValid)
            {
                if (mediaUploadVM.MediaFiles != null && mediaUploadVM.MediaFiles.Count > 0)
                {
                    try
                    {
                        foreach (var file in mediaUploadVM.MediaFiles)
                        {
                            //var file = mediaUploadVM.MediaFile;
                            if (file != null && file.Length > 0)
                            {
                                long maxSize = (long)5 * 1024 * 1024 * 1024;
                                long fileSize = file.Length; // tính bằng byte
                                if (fileSize > maxSize)
                                {
                                    ModelState.AddModelError(string.Empty, "File size exceeds the 5GB limit.");
                                    return View(mediaUploadVM);
                                }

                                //var allowedExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".mp4", ".mp3", ".pdf", ".docx", ".xlsx" };

                                // Thư mục lưu file (wwwroot/uploads)
                                var uploadsFolder = Path.Combine(_environment.WebRootPath, AppConfigs.UPLOAD_FOLDER);
                                if (!Directory.Exists(uploadsFolder))
                                {
                                    Directory.CreateDirectory(uploadsFolder);
                                }
                                // Tên file duy nhất để tránh trùng lặp
                                var extension = Path.GetExtension(file.FileName);
                                if (!AppConfigs.EXTENSIONS.Contains(extension.ToLower()))
                                {
                                    ModelState.AddModelError(string.Empty, "Unsupported file type.");
                                    return View(mediaUploadVM);
                                }

                                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                                var uniqueFileName = Guid.NewGuid().ToString() + extension;

                                var newMedia = new Medium
                                {
                                    Name = fileNameWithoutExtension,
                                    Description = mediaUploadVM.Description,
                                    FileName = uniqueFileName,
                                    Extension = extension
                                };
                                await _dbContext.Media.AddAsync(newMedia);

                                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, "Please select a valid media file.");
                            }
                        }
                        await _dbContext.SaveChangesAsync();
                        return RedirectToAction(nameof(Upload));
                    }
                    catch (Exception)
                    {
                        ModelState.AddModelError(string.Empty, "Please select a valid media file.");

                    }
                }
            }
            return View(mediaUploadVM);
        }


        public IActionResult UploadMediaModal()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadMediaModal(MediaUploadVM mediaUploadVM)
        {
            var isOK = false;
            if (ModelState.IsValid)
            {
                if (mediaUploadVM.MediaFiles != null && mediaUploadVM.MediaFiles.Count > 0)
                {
                    try
                    {
                        foreach (var file in mediaUploadVM.MediaFiles)
                        {
                            //var file = mediaUploadVM.MediaFile;
                            if (file != null && file.Length > 0)
                            {
                                long maxSize = (long)5 * 1024 * 1024 * 1024;
                                long fileSize = file.Length; // tính bằng byte
                                if (fileSize > maxSize)
                                {
                                    ModelState.AddModelError(string.Empty, "File size exceeds the 5GB limit.");
                                    return PartialView(mediaUploadVM);
                                }

                                //var allowedExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".mp4", ".mp3", ".pdf", ".docx", ".xlsx" };

                                // Thư mục lưu file (wwwroot/uploads)
                                var uploadsFolder = Path.Combine(_environment.WebRootPath, AppConfigs.UPLOAD_FOLDER);
                                if (!Directory.Exists(uploadsFolder))
                                {
                                    Directory.CreateDirectory(uploadsFolder);
                                }
                                // Tên file duy nhất để tránh trùng lặp
                                var extension = Path.GetExtension(file.FileName);
                                if (!AppConfigs.EXTENSIONS.Contains(extension.ToLower()))
                                {
                                    ModelState.AddModelError(string.Empty, "Unsupported file type.");
                                    return PartialView(mediaUploadVM);
                                }

                                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                                var uniqueFileName = Guid.NewGuid().ToString() + extension;

                                var newMedia = new Medium
                                {
                                    Name = fileNameWithoutExtension,
                                    Description = mediaUploadVM.Description,
                                    FileName = uniqueFileName,
                                    Extension = extension
                                };
                                await _dbContext.Media.AddAsync(newMedia);

                                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, "Please select a valid media file.");
                            }
                        }
                        await _dbContext.SaveChangesAsync();
                        isOK = true;
                        //return Json(new { isOK = isOK });
                        return Json(new { isOK });
                    }
                    catch (Exception)
                    {
                        ModelState.AddModelError(string.Empty, "Please select a valid media file.");

                    }
                }
            }
            return PartialView(mediaUploadVM);
        }


    }
}
