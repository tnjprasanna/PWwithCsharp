Feature: Login

@mytag
Scenario: Login with valid credentials
  Given Launch the login page "https://naveenautomationlabs.com/opencart/index.php?route=account/login"
	When provide the "<username>" and "<password>" 
	And click on the login button
	Then I should be redirected to the HomePage

	Examples:
      | username				| password		 |
      | tnjprasannav@gmail.com	| testaut0mation |