global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading.Tasks;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using System.Security.Claims;
global using System.Text;
global using System.Text.Json;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Serilog;
global using Microsoft.IdentityModel.Tokens;
global using FluentValidation;
global using Microsoft.Extensions.Logging;
global using System.Reflection;
global using Microsoft.OpenApi.Models;
global using System.ComponentModel.DataAnnotations;
global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
global using Microsoft.AspNetCore.Authorization;
global using System.IdentityModel.Tokens.Jwt;
global using Microsoft.Extensions.Caching.Distributed;
global using Newtonsoft.Json;
global using MailKit.Net.Smtp;
global using MimeKit;
global using AutoMapper;
global using Microsoft.AspNetCore.Identity.Data;
global using CloudinaryDotNet;
global using CloudinaryDotNet.Actions;
global using Microsoft.Extensions.Options;

global using HireLink.Models.Mapper;
global using HireLink.Utilities.Helper;


// Your project-specific namespaces
global using HireLinkAPI.Services;
global using HireLink.DataAccess.Data;
global using HireLink.Models.DTO;
global using HireLink.Models.Models;

global using HireLink.DataAccess.Repositories;
global using HireLink.Models.Validators;
global using FluentValidation.AspNetCore;
global using HireLinkAPI.Middlewares;
global using System.Net;

global using HireLinkAPI.Exceptions;
