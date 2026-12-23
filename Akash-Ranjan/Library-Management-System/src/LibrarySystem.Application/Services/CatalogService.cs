using LibrarySystem.Application.DTOs.Catalog;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class CatalogService : ICatalogService
{
    private readonly IUnitOfWork _uow;

    public CatalogService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IReadOnlyList<AuthorDto>> GetAuthorsAsync(CancellationToken ct = default)
    {
        var authors = await _uow.Authors.GetAllAsync(ct);
        return authors
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .Select(a => new AuthorDto
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName,
                FullName = a.FullName,
                Nationality = a.Nationality,
                Biography = a.Biography,
                BirthDate = a.BirthDate
            })
            .ToList();
    }

    public async Task<AuthorDto> CreateAuthorAsync(CreateAuthorDto dto, CancellationToken ct = default)
    {
        var author = new Author
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Nationality = dto.Nationality?.Trim(),
            Biography = dto.Biography?.Trim(),
            BirthDate = dto.BirthDate
        };

        await _uow.Authors.AddAsync(author, ct);
        await _uow.SaveChangesAsync(ct);

        return new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            FullName = author.FullName,
            Nationality = author.Nationality,
            Biography = author.Biography,
            BirthDate = author.BirthDate
        };
    }

    public async Task<IReadOnlyList<PublisherDto>> GetPublishersAsync(CancellationToken ct = default)
    {
        var publishers = await _uow.Publishers.GetAllAsync(ct);
        return publishers
            .OrderBy(p => p.Name)
            .Select(p => new PublisherDto
            {
                Id = p.Id,
                Name = p.Name,
                Address = p.Address,
                Phone = p.Phone,
                Email = p.Email,
                Website = p.Website
            })
            .ToList();
    }

    public async Task<PublisherDto> CreatePublisherAsync(CreatePublisherDto dto, CancellationToken ct = default)
    {
        var publisher = new Publisher
        {
            Name = dto.Name.Trim(),
            Address = dto.Address?.Trim(),
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            Website = dto.Website?.Trim()
        };

        await _uow.Publishers.AddAsync(publisher, ct);
        await _uow.SaveChangesAsync(ct);

        return new PublisherDto
        {
            Id = publisher.Id,
            Name = publisher.Name,
            Address = publisher.Address,
            Phone = publisher.Phone,
            Email = publisher.Email,
            Website = publisher.Website
        };
    }

    public async Task<IReadOnlyList<GenreDto>> GetGenresAsync(CancellationToken ct = default)
    {
        var genres = await _uow.Genres.GetAllAsync(ct);
        return genres
            .OrderBy(g => g.Name)
            .Select(g => new GenreDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description
            })
            .ToList();
    }

    public async Task<GenreDto> CreateGenreAsync(CreateGenreDto dto, CancellationToken ct = default)
    {
        var name = dto.Name.Trim();
        var exists = await _uow.Genres.AnyAsync(g => g.Name.ToLower() == name.ToLower(), ct);
        if (exists)
        {
            throw new BusinessRuleViolationException($"Genre '{name}' already exists.");
        }

        var genre = new Genre
        {
            Name = name,
            Description = dto.Description?.Trim()
        };

        await _uow.Genres.AddAsync(genre, ct);
        await _uow.SaveChangesAsync(ct);

        return new GenreDto
        {
            Id = genre.Id,
            Name = genre.Name,
            Description = genre.Description
        };
    }
}
