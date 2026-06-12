function checkLoginStatus()
{
    $.ajax({
    url: '/Register/CheckLoginStatus',// A new action to check if the user is logged in
        type: 'GET',
        success: function(response) {
            if (response.loggedIn)
            {
                // User is logged in, redirect to Add Wlog page with user info
                location.href = '/Register/Insert?Email=' + response.email;
            }
            else
            {
                // User is not logged in, show Toastr error message
                toastr.error("Please register first.");

                // Redirect to the registration page after the message
                setTimeout(function() {
                    location.href = '/Register/Register';
                }, 2000);  // Delay to show the toastr message before redirecting
            }

        },
        error: function() {
            alert("Error checking login status.");
        }
    });
}
