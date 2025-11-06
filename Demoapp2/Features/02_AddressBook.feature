@allure.epic:WebInterface
Feature: 02_AddressBook

A short summary of the feature

Background: 

	#Given I enter the valid "tnjprasannav@gmail.com" with valid "Test@123"
	Given Enter the valid role "Admin"
	When click the loginbutton
	#Then Home page should be display

@Test2  @allure.story:CreateLabels
Scenario Outline: Add the New Address
	Given Click the addressBook link 
	And Enter the details "<firstName>", "<lastName>", "<company>", "<address1>", "<city>", "<postCode>", "<country>", "<region>"
	When Click Continue
	Then validate the alert message

	Examples: 
		| firstName | lastName | company | address1         | city    | postCode | country | region     |
		| Suresh    | Kumar    | HCL     | 21, West Street  | Chennai | 603251   | India   | Tamil Nadu |
