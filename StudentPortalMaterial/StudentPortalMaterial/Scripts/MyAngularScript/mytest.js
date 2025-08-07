var app = angular.module("myApp", ['ngPatternRestrict']);


app.controller('myController', function ($scope, myService, $http) {
    $scope.emailFormat = /^[_a-z0-9]+(\.[_a-z0-9]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$/;
    $scope.images = [];
    $scope.login = function () {
        if ($scope.uid == undefined || $scope.uid=="") {
            swal("Alert","Please Enter Your User Id");
            return false;
        }
        if ($scope.pass == undefined || $scope.pass == "") {
            swal("Alert", "Please Enter Your Password");
            return false;
        }
        if (validateCaptcha() === "fail") {
            createCaptcha();
            $("#cpatchaTextBox").val("");
            swal("Alert", "Please Enter Valid Captcha");
            $("#cpatchaTextBox").focus();
            return false;
        }
        $("#loadL").show();
        var User = {
            Username: $scope.uid,
            Password: $scope.pass,
            LoginType: "Login",
            //UserType:"Regular Student"
            UserType:$("#uType").val()
        };
        var Path = "/Login/loginfunction";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            if (d.data.toString().indexOf("Ok:") != -1)
                window.location = d.data.toString().replace("Ok:", "");
            else {
                swal("Alert", d.data);
            }
            $("#loadL").hide();
        });
    }
    $scope.img="";
    var User3 = "";
    var Path3 = "/Login/GetPoster";
    var getData = myService.UserLogin(User3, Path3);
    getData.then(function (d) {
        $scope.images = d.data;
       
    });
    
    $scope.newuserid ="GLA"+ new Date().getFullYear()+"-";
    $('#exampleEmail').focus().val($('#exampleEmail').val());

    $scope.RecoverP = function () {
        $("#load").show();
        var User = {
            Type: $("#type option:selected").val(),
            UserId: $scope.rollno, 
            Email: $scope.email
        };
        var Path = "/Login/RecoverPass";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            if (d.data.toString().indexOf("Congrates") != -1) {
                swal("Success", d.data, "success");
                $scope.rollno = "";
                $scope.email = "";
                $("#closeM").click();
            }
            else {
                swal("Alert", d.data);
            }

            $("#load").hide();
        });
    }
    $scope.counrtyl = [];
    $scope.statel = [];
    $scope.districtl = [];
    $scope.country = "Country";
    $scope.state = "State";
    $scope.district = "District";
    $scope.gender = "Gender";
    $scope.getCountry = function () {

        var Path = "/Login/GetCountry";
        var noP = "";
        var getData = myService.UserLogin(noP, Path);
        getData.then(function success(d) {
            $scope.counrtyl = d.data;
        }, function error(d) {
            console.log("Error in Login -> GetCountry Function");
        })
        $scope.reset();
    }
    $scope.CountryChange = function () {
        var Path = "/Login/GetState";
        var noP = {
            Text: $scope.country,
            Value: ""
        };
        var getData1 = myService.UserLogin(noP, Path);
        getData1.then(function success(d) {
            $scope.statel = d.data;
        }, function error(d) {
            console.log("Error in Login -> GetState Function");
        });
    }
    $scope.StateChange = function () {
        var Path = "/Login/GetDistrict";
        var noP = {
            Text: $scope.country,
            Value: $scope.state
        };
        var getData2 = myService.UserLogin(noP, Path);
        getData2.then(function success(d) {
            $scope.districtl = d.data;
        }, function error(d) {
            console.log("Error in Login -> GetDistrict Function");
        });
    }
    $scope.reset = function () {
        $("#signupF").show();
        $("#signupAfterF").hide();
        $("#signupM").show();
        $("#afterSignup").hide();
        $scope.gender = "Gender";
        $scope.country = "Country";
        $scope.state = "State";
        document.getElementById("name").value = "";
        document.getElementById("fname").value = "";
        document.getElementById("roll").value = "";
        document.getElementById("contact").value = "";
        document.getElementById("cpatchaTextBox").value = "";
    }
    $scope.signupMe = function () {
        if($scope.gender==="Gender"){
            alert("Please Select Gender");
            document.getElementById("gender").focus();
            return false;
        }
        if ($scope.country === "Country") {
            alert("Please Select Your Country");
            document.getElementById("country").focus();
            return false;
        }
        if ($scope.state === "State") {
            alert("Please Select Your State");
            document.getElementById("state").focus();
            return false;
        }
        if ($scope.district === "District") {
            alert("Please Select Your District");
            document.getElementById("district").focus();
            return false;
        }
        if (document.getElementById("name").value === "") {
            alert("Please Enter Your Name");
            document.getElementById("name").focus();
            return false;
        }
        if (document.getElementById("fname").value === "") {
            alert("Please Enter Your Father Name");
            document.getElementById("fname").focus();
            return false;
        }
        if (document.getElementById("dob").value === "") {
            alert("Please Enter Your Date Of Birth");
            document.getElementById("dob").focus();
            return false;
        }
        if (document.getElementById("roll").value === "") {
            alert("Please Enter Your Roll Number");
            document.getElementById("roll").focus();
            return false;
        }
        if (document.getElementById("contact").value === "") {
            alert("Please Enter Your Contact Number");
            document.getElementById("contact").focus();
            return false;
        }
        if (document.getElementById("contact").value.length!=10) {
            alert("Invalid Contact Number.Please Check It.");
            document.getElementById("contact").focus();
            return false;
        }
        if (validateCaptcha()==="fail") {
            alert("Please Enter Valid Captcha.");
            document.getElementById("cpatchaTextBox").focus();
            return false;
        }
        if (confirm("Are You Sure Your 10th Roll No is `" + document.getElementById("roll").value + "` And Mobile No. is `" + document.getElementById("contact").value + "`")) {
            $("#loadSignup").show();
            var Path = "/Login/SignUp";
            var noP = {
                Gender: $scope.gender,
                Name: $scope.name,
                FName: $scope.fname,
                DOB:document.getElementById("dob").value,
                Contact:$scope.contact,
                RollNo:$scope.roll,
                Country:$scope.country,
                State:$scope.state,
                Dist: $scope.district
            };
            var getData1 = myService.UserLogin(noP, Path);
            getData1.then(function success(d) {
                console.log(d.data);
                if (d.data.toString().indexOf("Ok:") != -1) {
                    document.getElementById("TempRef").value = d.data.toString().replace("Ok:", "");
                    $("#signupF").hide();
                    $("#signupAfterF").show();
                    $("#signupM").hide();
                    $("#afterSignup").show();
                }
                else {
                    alert(d.data);
                    //if (d.data.toString().indexOf("Error:") != -1) {
                    //    window.location = d.data.toString().replace("Error:", "");
                    //}
                    //else {
                    //    createCaptcha();
                    //    alert(result);
                    //}
                }
                $("#loadSignup").hide();
            }, function error(d) {
                console.log("Error in Login -> Signup Function");
            });
            
        }
    }

    $scope.ResendOTP = function () {
        $("#loadSignup").show();
        var Path = "/Login/ResendMyOTP";
        var noP = {
            Text: document.getElementById("TempRef").value,
            Value: $scope.contact
        };
        var getData = myService.UserLogin(noP, Path);
        getData.then(function success(d) {
            if (d.data.toString().indexOf("Ok:") != -1) {
                var vv = d.data.toString().replace("Ok:", "");
                if (isNaN(vv) == false) {
                    if (parseInt(vv) >= 2) {
                        linkresendotp.style.display = "none";
                    }
                }
                document.getElementById("otp").value = "";
                alert('You Have Received Another OTP.. Please Use Latest OTP For Verification..');
                document.getElementById("otp").focus();
                $("#loadSignup").hide();
            }
            else {
                alert(d.data);
                //if (d.data.toString().indexOf("Error:") != -1) {
                //    window.location = d.data.toString().replace("Error:", "");
                //}
                //else {
                //    alert(d.data);
                //}
            }
        }, function error(d) {
            console.log("Error in Login -> GetCountry Function");
        })
    }

    $scope.verifyOtp = function () {
        if (document.getElementById("otp").value == "") {
            alert("Please Type OTP Received");
            document.getElementById("otp").focus();
            return false;
        }
        if (document.getElementById("otp").value.length != 6) {
            alert("Please Type Valid 6-Digit OTP");
            document.getElementById("otp").value = "";
            document.getElementById("otp").focus();
            return false;
        }

        $("#loadSignup").show();
        var Path = "/Login/ValidateMyOTP";
        var noP = {
            refNo: document.getElementById("TempRef").value,
            Conatct: $scope.contact,
            Otp: $scope.otp
        };
        var getData2 = myService.UserLogin(noP, Path);
        getData2.then(function success(d) {
            if (d.data.toString().indexOf("Ok:") != -1) {
                $("#close").click();
                alert('You OTP Verification Has been Completed Successfully. ' + d.data.toString().replace("Ok:", "").split('#')[0]);
                var User = {
                    Username: d.data.toString().split('#')[1],
                    Password: d.data.toString().split('#')[2],
                    LoginType: "Login",
                    UserType: "New Admission"
                };
                var Path = "/Login/loginfunction";
                var getData = myService.UserLogin(User, Path);
                getData.then(function (d) {
                    if (d.data.toString().indexOf("Ok:") != -1)
                        window.location = d.data.toString().replace("Ok:", "");
                    else {
                        swal("Alert", d.data);
                    }
                });
                
            }
            else {
                alert(d.data);
                //if (d.data.toString().indexOf("Error:") != -1) {
                //    window.location = d.data.toString().replace("Error:", "");
                //}
                //else {
                //    alert(d.data);
                //    document.getElementById("otp").value = "";
                //    document.getElementById("otp").focus();

                //}
            }
            $("#loadSignup").hide();
        }, function error(d) {
            console.log("Error in Login -> GetDistrict Function");
        });
    }

    $scope.forgotNewAdd = function () {
        if (document.getElementById("newuserid").value == "" || document.getElementById("newuserid").value.toString().trim().length != 16) {
            alert("Please Enter Your 16 Digit GLA Registration No. Received During Registration");
            document.getElementById("newuserid").focus();
            return false;
        }
        if (document.getElementById("newdob").value.toString().trim() == "") {
            alert("Please Enter Your Date of Birth As Per 10th Marksheet");
            document.getElementById("newdob").focus();
            return false;
        }

        if (document.getElementById("newroll").value.toString().trim().length < 3) {
            alert("Please Enter Your Valid 10th Roll No.");
            document.getElementById("newroll").focus();
            return false;
        }
        if (confirm('Would You Like To Receive Your Login Credentials On Your Regigstered Contact No.')) {
            $("#load2").show();
            var Path = "/Login/NewAdmissionForgot";
            var noP = {
                refNo:document.getElementById("newuserid").value,
                Conatct: document.getElementById("newdob").value,
                Otp: document.getElementById("newroll").value
            };
            var getData1 = myService.UserLogin(noP, Path);
            getData1.then(function success(d) {
                if (d.data.toString().indexOf("Ok:") != -1) {
                    $("#close2").click();
                    alert('You Will Receive Your Login Details Shortly To Your Registered Mobile No. `' + d.data.toString().replace("Ok:", "") + '`');
                    document.getElementById("newuserid").value = "";
                    document.getElementById("newdob").value = "";
                    document.getElementById("newroll").value = "";
                }
                else {
                    alert(d.data);
                    //if (d.data.toString().indexOf("Error:") != -1) {
                    //    window.location = result.toString().replace("Error:", "");
                    //}
                    //else {
                    //    alert(d.data);
                    //}
                }
                $("#load2").hide();
            }, function error(d) {
                console.log("Error in Login -> NewAdmissionForgot Function");
            });
        }
    }

    $scope.slider = [];
   
});
app.service("myService", function ($http) {
    this.UserLogin = function (User, Path) {
        var response = $http({
            method: "post",
            url: Path,
            data: JSON.stringify(User),
            dataType: "json"
        });
        return response;
    }
});


function typeChange() {
    if (document.getElementById("type").value == "Regular Student") {
        $("#newAdd").hide();
        $("#regular").show();
    } else {
        $("#newAdd").show();
        $("#regular").hide();
    }
}
function uTypeChange() {
    
    if (document.getElementById("uType").value == "Regular Student") {
        document.getElementById("exampleEmail").value="";
    } else {
        document.getElementById("exampleEmail").value = "GLA" + new Date().getFullYear() + "-";
    }
    $('#exampleEmail').focus().val($('#exampleEmail').val());
}
var code;
function createCaptcha() {
    //clear the contents of captcha div first 
    document.getElementById('captcha').innerHTML = "";
    var charsArray = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghjkmnpqrst";
    var lengthOtp = 5;
    var captcha = [];
    for (var i = 0; i < lengthOtp; i++) {
        //below code will not allow Repetition of Characters
        var index = Math.floor(Math.random() * charsArray.length + 1); //get the next character from the array
        if (captcha.indexOf(charsArray[index]) == -1)
            captcha.push(charsArray[index]);
        else i--;
    }
    var canv = document.createElement("canvas");
    canv.id = "captcha";
    canv.width = 100;
    canv.height = 50;
    var ctx = canv.getContext("2d");
    ctx.font = "25px Georgia";
    ctx.strokeText(captcha.join(""), 0, 30);
    code = captcha.join("");
    document.getElementById("captcha").appendChild(canv);
    
}
function validateCaptcha() {
    
    event.preventDefault();
    if (document.getElementById("cpatchaTextBox").value == code) {
        return "success"
    } else {
        //createCaptcha();
        return "fail";
    }
}


