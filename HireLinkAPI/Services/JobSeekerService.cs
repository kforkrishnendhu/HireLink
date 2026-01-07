using System;

namespace HireLinkAPI.Services
{
    public class JobSeekerService : IJobSeekerService
    {
        private readonly IJobSeekerRepository _jobSeekerRepository;
        private readonly IMapper _mapper;

        public JobSeekerService(IJobSeekerRepository jobSeekerRepository, IMapper mapper)
        {
            _jobSeekerRepository = jobSeekerRepository;
            _mapper = mapper;
        }

        public async Task<JobSeekerProfileDto> GetJobSeekerByIdAsync(int userId)
        {
            var jobSeeker = await _jobSeekerRepository.GetJobSeekerByIdAsync(userId)
            ?? throw new NotFoundException("JobSeeker profile not found");

            var resultDto = _mapper.Map<JobSeekerProfileDto>(jobSeeker);
            return resultDto;
        }


        public async Task<JobSeekerProfileDto> UpdateJobSeekerProfileAsync(int jobSeekerId, JobSeekerProfileDto updatedDto)
        {
            var jobSeeker = await _jobSeekerRepository.GetJobSeekerByIdAsync(jobSeekerId);
            if (jobSeeker == null)
                throw new NotFoundException("JobSeeker profile not found");

            _mapper.Map(updatedDto, jobSeeker);

            //child tables.....
            SyncExperiences(jobSeeker, updatedDto.Experiences);
            SyncEducations(jobSeeker, updatedDto.Educations);
            SyncCertifications(jobSeeker, updatedDto.Certifications);
            SyncPortfolioLinks(jobSeeker, updatedDto.PortfolioLinks);
            SyncSkills(jobSeeker, updatedDto.Skills);
            SyncResumes(jobSeeker, updatedDto.Resumes);

            await _jobSeekerRepository.UpdateAsync(jobSeeker);

            var resultDto = _mapper.Map<JobSeekerProfileDto>(jobSeeker);

            return resultDto;
        }

        private void SyncExperiences(JobSeeker jobSeeker, List<ExperienceDto> updated)
        {
            var removed = jobSeeker.Experiences.Where(e => !updated.Any(u => u.ExperienceId == e.ExperienceId)).ToList();
            foreach (var exp in removed)
                jobSeeker.Experiences.Remove(exp);

            foreach (var dto in updated)
            {
                var existing = jobSeeker.Experiences.FirstOrDefault(e => e.ExperienceId == dto.ExperienceId);

                if (existing != null)
                {
                    _mapper.Map(dto, existing);
                }
                else
                {
                    var newExp = _mapper.Map<Experience>(dto);
                    jobSeeker.Experiences.Add(newExp);
                }
            }
        }

        private void SyncEducations(JobSeeker jobSeeker, List<EducationDto> updated)
        {
            var removed = jobSeeker.Educations.Where(e => !updated.Any(u => u.EducationId == e.EducationId)).ToList();
            foreach (var edu in removed)
                jobSeeker.Educations.Remove(edu);

            foreach (var dto in updated)
            {
                var existing = jobSeeker.Educations.FirstOrDefault(e => e.EducationId == dto.EducationId);

                if (existing != null)
                {
                    _mapper.Map(dto, existing);
                }
                else
                {
                    var newEdu = _mapper.Map<Education>(dto);
                    jobSeeker.Educations.Add(newEdu);
                }
            }
        }

        private void SyncCertifications(JobSeeker jobSeeker, List<CertificationDto> updated)
        {
            var removed = jobSeeker.Certifications.Where(e => !updated.Any(u => u.CertificationId == e.CertificationId)).ToList();
            foreach (var certi in removed)
                jobSeeker.Certifications.Remove(certi);

            foreach (var dto in updated)
            {
                var existing = jobSeeker.Certifications.FirstOrDefault(e => e.CertificationId == dto.CertificationId);

                if (existing != null)
                {
                    _mapper.Map(dto, existing);
                }
                else
                {
                    var newCerti = _mapper.Map<Certification>(dto);
                    jobSeeker.Certifications.Add(newCerti);
                }
            }
        }

        private void SyncPortfolioLinks(JobSeeker jobSeeker, List<PortfolioLinkDto> updated)
        {
            var removed = jobSeeker.PortfolioLinks.Where(e => !updated.Any(u => u.PortfolioId == e.PortfolioId)).ToList();
            foreach (var port in removed)
                jobSeeker.PortfolioLinks.Remove(port);

            foreach (var dto in updated)
            {
                var existing = jobSeeker.PortfolioLinks.FirstOrDefault(e => e.PortfolioId == dto.PortfolioId);

                if (existing != null)
                {
                    _mapper.Map(dto, existing);
                }
                else
                {
                    var newPort = _mapper.Map<PortfolioLink>(dto);
                    jobSeeker.PortfolioLinks.Add(newPort);
                }
            }
        }

        private void SyncSkills(JobSeeker jobSeeker, List<SkillDto> updated)
        {
            var removed = jobSeeker.Skills.Where(e => !updated.Any(u => u.SkillId == e.SkillId)).ToList();
            foreach (var skill in removed)
                jobSeeker.Skills.Remove(skill);

            foreach (var dto in updated)
            {
                var existing = jobSeeker.Skills.FirstOrDefault(e => e.SkillId == dto.SkillId);

                if (existing != null)
                {
                    _mapper.Map(dto, existing);
                }
                else
                {
                    var newSkill = _mapper.Map<Skill>(dto);
                    jobSeeker.Skills.Add(newSkill);
                }
            }
        }

        private void SyncResumes(JobSeeker jobSeeker, List<ResumeDto> updated)
        {
            var removed = jobSeeker.Resumes.Where(e => !updated.Any(u => u.ResumeId == e.ResumeId)).ToList();
            foreach (var res in removed)
                jobSeeker.Resumes.Remove(res);

            foreach (var dto in updated)
            {
                var existing = jobSeeker.Resumes.FirstOrDefault(e => e.ResumeId == dto.ResumeId);

                if (existing != null)
                {
                    _mapper.Map(dto, existing);
                }
                else
                {
                    var newRes = _mapper.Map<Resume>(dto);
                    jobSeeker.Resumes.Add(newRes);
                }
            }
        }
    }
}

