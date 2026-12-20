using Microsoft.Extensions.Logging;

using SharpEngine.Telemetry;
using EngineDefaults = SharpEngine.Core.Defaults.Defaults;

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Abstractions;
using System.Linq;

namespace SharpEngine.Core.UI.Text.Fonts;

/// <summary>
///     Simple font manager responsible for scanning a fonts directory and providing Font objects.
///     Detailed glyph parsing and metrics are handled by later milestones.
/// </summary>
public class FontManager
{
    // TODO: Replace through dependency injection.

    /// <summary>
    ///     Gets the singleton instance of the font manager.
    /// </summary>
    /// <remarks>This property provides a shared <see cref="FontManager"/> instance. It is slated for
    /// replacement through dependency injection.</remarks>
    public static FontManager Instance { get; } = new FontManager();
    private readonly Dictionary<string, Font> _fontCache = new(StringComparer.OrdinalIgnoreCase);

    private readonly IFileSystem _fileSystem;
    private readonly ILogger<FontManager> _logger;

    private FontManager(IFileSystem? fileSystem = null)
    {
        _fileSystem = fileSystem ?? new FileSystem();
        _logger = LoggingExtensions.CreateLogger<FontManager>();

        // Attempt to pre-load fonts from default directory if present
        try
        {
            if (_fileSystem.Directory.Exists(EngineDefaults.FontsDirectory))
                LoadFontsFromDirectory(EngineDefaults.FontsDirectory);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load fonts from default directory '{DefaultDir}'.", EngineDefaults.FontsDirectory);
        }
    }

    /// <summary>
    ///     Loads all font files found in the specified directory.
    ///     Supported extensions: .ttf, .otf
    /// </summary>
    /// <param name="directory">Directory to scan for font files.</param>
    public void LoadFontsFromDirectory(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory))
            throw new ArgumentNullException(nameof(directory));

        if (!_fileSystem.Directory.Exists(directory))
            return;

        var files = _fileSystem.Directory.GetFiles(directory, "*.*", SearchOption.TopDirectoryOnly)
            .Where(f => f.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".otf", StringComparison.OrdinalIgnoreCase));

        foreach (var file in files)
        {
            try
            {
                var font = new Font(file);
                _fontCache[font.Name] = font;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to load font from file '{FontFile}'.", file);
            }
        }
    }

    /// <summary>
    ///     Loads a single font file and returns the Font object.
    /// </summary>
    /// <param name="filePath">Path to the font file to load.</param>
    /// <returns>The loaded Font object.</returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="FileNotFoundException"></exception>
    public Font LoadFont(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentNullException(nameof(filePath));

        if (!_fileSystem.File.Exists(filePath))
            throw new FileNotFoundException("Font file not found", filePath);

        var font = new Font(filePath);
        _fontCache[font.Name] = font;
        return font;
    }

    /// <summary>
    ///     Attempts to get a loaded font by name.
    /// </summary>
    /// <param name="name">The name of the font to retrieve.</param>
    /// <param name="font">When this method returns, contains the Font object if found; otherwise, null.</param>
    /// <returns>True if the font was found; otherwise, false.</returns>
    public bool TryGetFont(string name, out Font? font)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            font = null;
            return false;
        }

        // Try exact key first
        if (_fontCache.TryGetValue(name, out font))
            return true;

        // Fallback: try match by family name
        font = _fontCache.Values.FirstOrDefault(f => string.Equals(f.FamilyName, name, StringComparison.OrdinalIgnoreCase));
        return font != null;
    }

    /// <summary>
    ///     Gets all available font names (file-based keys).
    /// </summary>
    public IReadOnlyCollection<string> AvailableFonts => _fontCache.Keys.ToList().AsReadOnly();
}
