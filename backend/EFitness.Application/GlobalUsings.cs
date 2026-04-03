// ================================================
// Global using directives — shared across all feature modules
// ================================================

global using MediatR;
global using FluentValidation;
global using EFitness.Application.Abstractions;
global using EFitness.Application.Common;
global using Microsoft.EntityFrameworkCore;
global using System.Text.Json.Serialization;
global using Microsoft.AspNetCore.Identity;
global using EFitness.Domain.Entities;
global using EFitness.Application.Common.Exceptions;
global using ValidationException = EFitness.Application.Common.Exceptions.ValidationException;
