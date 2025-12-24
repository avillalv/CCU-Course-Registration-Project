using System;
using Xunit;
using cs330_proj1;
using System.Collections.Generic;
using Moq;
using System.Linq;


namespace courseproject.tests
{
    public class CourseServicesTests
    {
        [Fact]
        public void GetOfferingsByGoalIdAndSemester_GoalNotFound_ExceptionThrown()
        {
            // Arrange
            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(GetTestCourses());
            mockRepository.Setup(m => m.Goals).Returns(new List<CoreGoal>(){
            new CoreGoal() {
                Courses = GetTestCourses(),
                Description = "test",
                Id = "CG1",
                Name = "English Literacy"
            }
            });

            mockRepository.Setup(m => m.Offerings).Returns(new List<CourseOffering>() {
                new CourseOffering() {
                    Section = "1",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses().First()
                }
            });

            var courseServices = new CourseServices(mockRepository.Object);
            var goalId = "CG5";
            var semester = "Spring 2021";

            // Act/Assert
            Assert.Throws<Exception>(() => courseServices.GetOfferingsByGoalIdAndSemester(goalId, semester));
        }


        [Fact]
        public void GetOfferingsByGoalIdAndSemester_GoalIsFoundAndOneCourseOfferingIsInSemester_OfferingIsReturned()
        {
            // Arrange
            var course = new Course() {
                Name= "ARTD 201",
                Title="graphic design",
                Credits=3.0,
                Description="graphic design descr"
            };

            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(new List<Course> {
                course});

            mockRepository.Setup(m => m.Goals).Returns(new List<CoreGoal>(){
            new CoreGoal() {
                Courses = GetTestCourses(),
                Description = "test",
                Id = "CG1",
                Name = "English Literacy"
            }
            });

            mockRepository.Setup(m => m.Offerings).Returns(new List<CourseOffering>() {
                new CourseOffering() {
                    Section = "1",
                    Semester = "Spring 2021",
                    TheCourse = course
                }
            });

            
            var goalId = "CG1";
            var semester = "Spring 2021";
            var courseServices = new CourseServices(mockRepository.Object);

            //Act
            var result = courseServices.GetOfferingsByGoalIdAndSemester(goalId, semester);

            // Assert
            var itemInList = Assert.Single(result);
            // Assert.Equal(2, result.Count());
            Assert.Equal(semester, itemInList.Semester);
            Assert.Equal(course.Name, itemInList.TheCourse.Name);
            
           
        }

        //Add unit tests for GetOfferingsByGoalIdAndSemester_GoalIsFoundAndMultipleCourseOfferingsAreInSemester_OfferingsAreReturned()
        [Fact]
        public void GetOfferingsByGoalIdAndSemester_GoalIsFoundAndMultipleCourseOfferingsAreInSemester_OfferingsAreReturned()
        {
            // Arrange
            var courses = GetTestCourses();

            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(courses);

            mockRepository.Setup(m => m.Goals).Returns(new List<CoreGoal>(){
            new CoreGoal() {
                Courses = GetTestCourses(),
                Description = "test",
                Id = "CG1",
                Name = "English Literacy"
            }
            });

            mockRepository.Setup(m => m.Offerings).Returns(new List<CourseOffering>() {
                new CourseOffering() {
                    Section = "1",
                    Semester = "Spring 2021",
                    TheCourse = courses.First()
                }, 
                new CourseOffering() {
                    Section = "1",
                    Semester = "Spring 2021",
                    TheCourse = courses[1]
                }
            });

            
            var goalId = "CG1";
            var semester = "Spring 2021";
            var courseServices = new CourseServices(mockRepository.Object);

            //Act
            var result = courseServices.GetOfferingsByGoalIdAndSemester(goalId, semester);

            // Assert
            Assert.Equal(2, result.Count());
            Assert.All(result, offering => Assert.Equal(semester, offering.Semester));
            Assert.Contains(result, offering => offering.TheCourse.Name == courses[0].Name);
            Assert.Contains(result, offering => offering.TheCourse.Name == courses[1].Name);

            
           
        }
        // Add unit test for GetOfferingsByGoalIdAndSemester_GoalIsFoundAndNoCourseOfferingIsInSemester_EmptyListIsReturned()
        [Fact]
        public void GetOfferingsByGoalIdAndSemester_GoalIsFoundAndNoCourseOfferingIsInSemester_EmptyListIsReturned()
        {
            // Arrange
            var course = new Course() {
                Name = "ARTD 201",
                Title = "graphic design",
                Credits = 3.0,
                Description = "graphic design descr"
            };

            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(new List<Course> { course });

            mockRepository.Setup(m => m.Goals).Returns(new List<CoreGoal>(){
                new CoreGoal() {
                    Courses = new List<Course> { course },
                    Description = "test",
                    Id = "CG1",
                    Name = "English Literacy"
                }
            });

            
            mockRepository.Setup(m => m.Offerings).Returns(new List<CourseOffering>() {
                new CourseOffering() {
                    Section = "1",
                    Semester = "Fall 2021",
                    TheCourse = course
                }
            });

            var goalId = "CG1";
            var semester = "Spring 2021"; 
            var courseServices = new CourseServices(mockRepository.Object);

            // Act
            var result = courseServices.GetOfferingsByGoalIdAndSemester(goalId, semester);

            // Assert
            Assert.Empty(result);
        }

        // 2. Unit test for GetCourses()
        [Fact]
        public void GetCourses_CoursesAreAvailable_CoursesAreReturned()
        {
            // Arrange
            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(GetTestCourses());

            var courseServices = new CourseServices(mockRepository.Object);

            // Act
            var result = courseServices.GetCourses();

            // Assert
            Assert.Equal(2, result.Count());
        }

        // 3. Unit test for GetCourseOfferingsBySemester()
        [Fact]
        public void GetCourseOfferingsBySemester_SemesterIsValid_OfferingsAreReturned()
        {
            // Arrange
            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(GetTestCourses());

            mockRepository.Setup(m => m.Goals).Returns(new List<CoreGoal>(){
                new CoreGoal() {
                    Courses = GetTestCourses(),
                    Description = "test",
                    Id = "CG1",
                    Name = "English Literacy"
                }
            });

            mockRepository.Setup(m => m.Offerings).Returns(new List<CourseOffering>() {
                new CourseOffering() {
                    Section = "1",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses().First()
                },
                new CourseOffering() {
                    Section = "2",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses()[1]
                }
            });

            var semester = "Spring 2021";
            var courseServices = new CourseServices(mockRepository.Object);

            // Act
            var result = courseServices.GetCourseOfferingsBySemester(semester);

            // Assert
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public void GetCourseOfferingsBySemester_SemesterIsInvalid_EmptyListIsReturned()
        {
            // Arrange
            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(GetTestCourses());

            mockRepository.Setup(m => m.Goals).Returns(new List<CoreGoal>(){
                new CoreGoal() {
                    Courses = GetTestCourses(),
                    Description = "test",
                    Id = "CG1",
                    Name = "English Literacy"
                }
            });

            mockRepository.Setup(m => m.Offerings).Returns(new List<CourseOffering>() {
                new CourseOffering() {
                    Section = "1",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses().First()
                },
                new CourseOffering() {
                    Section = "2",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses()[1]
                }
            });

            var semester = "Fall 2021";
            var courseServices = new CourseServices(mockRepository.Object);

            // Act
            var result = courseServices.GetCourseOfferingsBySemester(semester);

            // Assert
            Assert.Empty(result);
        }

        // 4. Unit test GetCourseOfferingsBySemesterAndDept()
        [Fact]
        public void GetCourseOfferingsBySemesterAndDept_SemesterAndDeptAreValid_OfferingsAreReturned()
        {
            // Arrange
            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(GetTestCourses());

            mockRepository.Setup(m => m.Goals).Returns(new List<CoreGoal>(){
                new CoreGoal() {
                    Courses = GetTestCourses(),
                    Description = "test",
                    Id = "CG1",
                    Name = "English Literacy"
                }
            });

            mockRepository.Setup(m => m.Offerings).Returns(new List<CourseOffering>() {
                new CourseOffering() {
                    Section = "1",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses().First()
                },
                new CourseOffering() {
                    Section = "2",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses()[1]
                }
            });

            var semester = "Spring 2021";
            var department = "ARTD";
            var courseServices = new CourseServices(mockRepository.Object);

            // Act
            var result = courseServices.GetCourseOfferingsBySemesterAndDept(semester, department);

            // Assert
            Assert.Equal(1, result.Count());
        }

        [Fact]
        public void GetCourseOfferingsBySemesterAndDept_SemesterAndDeptAreInvalid_EmptyListIsReturned()
        {
            // Arrange
            var mockRepository = new Mock<ICourseRepository>();
            mockRepository.Setup(m => m.Courses).Returns(GetTestCourses());

            mockRepository.Setup(m => m.Goals).Returns(new List<CoreGoal>(){
                new CoreGoal() {
                    Courses = GetTestCourses(),
                    Description = "test",
                    Id = "CG1",
                    Name = "English Literacy"
                }
            });

            mockRepository.Setup(m => m.Offerings).Returns(new List<CourseOffering>() {
                new CourseOffering() {
                    Section = "1",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses().First()
                },
                new CourseOffering() {
                    Section = "2",
                    Semester = "Spring 2021",
                    TheCourse = GetTestCourses()[1]
                }
            });

            var semester = "Fall 2021";
            var department = "ARTD";
            var courseServices = new CourseServices(mockRepository.Object);

            // Act
            var result = courseServices.GetCourseOfferingsBySemesterAndDept(semester, department);

            // Assert
            Assert.Empty(result);
        }

        private List<Course> GetTestCourses()
        {
            return new List<Course>(){
            new Course() {
                Name="ARTD 201",
                Title="graphic design",
                Credits=3.0,
                Description="graphic design descr"

            },
            new Course() {
                Name="ARTS 101",
                Title="art studio",
                Credits=3.0,
                Description="studio descr"

            }
            };
        }

    }
}
