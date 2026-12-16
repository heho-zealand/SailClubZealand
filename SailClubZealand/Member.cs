using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubZealand
{
    public class Member
    {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Address { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public DateTime DateOfBirth { get; set; }
            public DateTime MemberSince { get; set; }
            public bool IsActive { get; set; }

            // Beregnede properties
            public string FullName
            {
                get { return FirstName + " " + LastName; }
            }

            public int Age
            {
                get
                {
                    int age = DateTime.Today.Year - DateOfBirth.Year;

                    if (DateOfBirth.Date > DateTime.Today.AddYears(-age))
                    {
                        age--;
                    }

                    return age;
                }
            }

            // Constructor
            public Member()
            {
                FirstName = string.Empty;
                LastName = string.Empty;
                Address = string.Empty;
                Phone = string.Empty;
                Email = string.Empty;
            }

            public Member(int id, string firstName,
                          string lastName, string address,
                          string phone, string email,
                          DateTime dateOfBirth)
            {
                Id = id;
                FirstName = firstName;
                LastName = lastName;
                Address = address;
                Phone = phone;
                Email = email;
                DateOfBirth = dateOfBirth;
                MemberSince = DateTime.Today;
                IsActive = true;
            }

            public override string ToString()
            {
                return $"{Id}: {FullName}, {Email}, {Age} år";
            }
        }
    }



