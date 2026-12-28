using StepExpress.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Infrastructure.FileStorage
{
	public class LocalFileStorageService : IFileStorageService
	{

		private readonly string _webRootPath;

		public LocalFileStorageService(string webRootPath)
		{
			_webRootPath = webRootPath ?? throw new ArgumentNullException(nameof(webRootPath));
		}


		public async Task<string> SaveFileAsync(
			Stream stream, 
			string fileName,  // up;pads/dsdds.png
			string contentType, string? folder = null, CancellationToken cancellationToken = default)
		{
		   var extension = Path.GetExtension(fileName);
           var newFileName = $"{Guid.NewGuid()}{extension}";

			var folderPath = string.IsNullOrEmpty(folder) ? Path.Combine(_webRootPath, "uploads") : Path.Combine(_webRootPath, folder);

			Directory.CreateDirectory(folderPath);
			var fullPath = Path.Combine(folderPath, newFileName);
			
			
			await using var fileStream = new FileStream(fullPath, FileMode.Create);

			await stream.CopyToAsync(fileStream, cancellationToken);
			return string.IsNullOrWhiteSpace(folder) ? $"/uploads/{newFileName}" : $"{folder}/{newFileName}";
		}

		public Task DeleteFileAsync(string filePath, CancellationToken cancellationToken = default)
		{
			var fullPath = Path.Combine(_webRootPath, filePath.TrimStart('/'));
			if (File.Exists(fullPath))
			{
				File.Delete(fullPath);
			}
			return Task.CompletedTask;
		}

	}
}
