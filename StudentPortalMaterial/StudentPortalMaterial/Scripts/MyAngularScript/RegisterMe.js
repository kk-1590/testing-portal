app.filter('to_trusted', ['$sce', function ($sce) {
    return function (text) {
        return $sce.trustAsHtml(text);
    };
}]);
app.filter('unique', function () {
    return function (items, filterOn) {
        if (filterOn === false) {
            return items;
        }
        if ((filterOn || angular.isUndefined(filterOn)) && angular.isArray(items)) {
            var hashCheck = {}, newItems = [];

            var extractValueToCompare = function (item) {
                if (angular.isObject(item) && angular.isString(filterOn)) {
                    return item[filterOn];
                } else {
                    return item;
                }
            };

            angular.forEach(items, function (item) {
                var valueToCheck, isDuplicate = false;

                for (var i = 0; i < newItems.length; i++) {
                    if (angular.equals(extractValueToCompare(newItems[i]), extractValueToCompare(item))) {
                        isDuplicate = true;
                        break;
                    }
                }
                if (!isDuplicate) {
                    newItems.push(item);
                }
            });
            items = newItems;
        }
        return items;
    };
});
app.directive('numericonly', function () {
    return {
        require: 'ngModel',
        link: function (scope, element, attr, ngModelCtrl) {
            function fromUser(text) {
                var transformedInput = text.replace(/[^0-9]/g, '');
                if (transformedInput !== text) {
                    ngModelCtrl.$setViewValue(transformedInput);
                    ngModelCtrl.$render();
                }
                return transformedInput;
            }
            ngModelCtrl.$parsers.push(fromUser);
        }
    };
});
app.controller('HomeCtrl', function ($scope, myService) {
    $scope.isParentOtpRequired = true;
    $scope.ShowValidateByParentOtpPanel = "No";
    $scope.Dues = [];
    $scope.Domain = [];
    $scope.Edu = [];
    $scope.Specialization = [];
    $scope.fileName = "NA";
    $scope.ph_numbr = /^\+?\d{10}$/;
    $scope.emailFormat = /^[a-z]+[a-z0-9._]+@[a-z]+\.[a-z.]{2,5}$/;
    $scope.ph_numbr = /^\+?\d{10}$/;
    $scope.getSelectedRating = function (outerIndex, innerIndex, rating) {
        $("#G" + outerIndex + "Q" + innerIndex + "R").val(rating);
    }
    $scope.range = function (n) {
        return new Array(n);
    };
    $scope.disabilityTypes = [
        "Physical Disability",
        "Sensory Disability",
        "Intellectual Disability",
        "Learning Disability",
        "Mental Health Disability",
        "Neurological Disability",
        "Developmental Disability",
        "Invisible Disability"
    ];
    $scope.disabilityPer = [];
    for (let i = 10; i <= 100; i++) {
        $scope.disabilityPer.push(i);
    }
    $scope.StudingConsent = "";
    $scope.StudingConsentClick = function (dVal) {
        $scope.StudingConsent = dVal;
    }

    $scope.AlumniConsent = "";
    $scope.AlumniConsentClick = function (dVal) {
        $scope.AlumniConsent = dVal;
    }

    $scope.answerList = [];
    $scope.courseList = [];
    $scope.LoadDues = function () {
        var Path = "/Home/ShowDues";
        var noP = "";
        var feeD = myService.UserLogin(noP, Path);
        feeD.then(function (d) {
            $scope.Dues = d.data.Duelist;
            $scope.isParentOtpRequired = d.data.isParentOtpRequired;
            console.log("isParentOtpRequired:"+$scope.isParentOtpRequired);
            if ($scope.Dues[0].TraningVisible == "YES") {
                $scope.LoadDomain();
            }
            if ($scope.Dues[0].Specelization == 'YES') {
                $scope.LoadSpecilizaton();
            }
            if ($scope.Dues[0].PlacementConsent == 'YES') {
                $scope.LoadPlacementQuestion();
            }
            if (d.data.Duelist.length ==1) {
                $("#tab-content-0").show();
            }
            {
                $scope.Edu = d.data.Edulist;
                $scope.ngTenStream = $scope.Edu[0].StreamTen;
                $scope.ng10Board = $scope.Edu[0].Board10;
                $scope.ng10Year = $scope.Edu[0].PassingYear10;
                $scope.ng10Subject = $scope.Edu[0].Subject10;
                $scope.ng10MMarks = $scope.Edu[0].MaxMarks10;
                $scope.ng10MarksO = $scope.Edu[0].MarkObtains10;
                $scope.ng10Percentage = $scope.Edu[0].Percentage10;

                $scope.ng12Stream = $scope.Edu[0].Stream12;
                $scope.ng12Board = $scope.Edu[0].Board12;
                $scope.ng12Year = $scope.Edu[0].PassingYear12;
                $scope.ng12Subject = $scope.Edu[0].Subject12;
                $scope.ng12MMarks = $scope.Edu[0].MaxMarks12;
                $scope.ng12MarksO = $scope.Edu[0].MarkObtains12;
                $scope.ng12Percentage = $scope.Edu[0].Percentage12;

                $scope.nggraStream = $scope.Edu[0].Stream13;
                $scope.nggraBoard = $scope.Edu[0].Board13;
                $scope.nggraYear = $scope.Edu[0].PassingYear13;
                $scope.nggraSubject = $scope.Edu[0].Subject13;
                $scope.nggraMMarks = $scope.Edu[0].MaxMarks13;
                $scope.nggraMarksO = $scope.Edu[0].MarkObtains13;
                $scope.nggraPercentage = $scope.Edu[0].Percentage13;
                
                $scope.ngpostStream = $scope.Edu[0].Stream14;
                $scope.ngpostBoard = $scope.Edu[0].Board14;
                $scope.ngpostYear = $scope.Edu[0].PassingYear14;
                $scope.ngpostSubject = $scope.Edu[0].Subject14;
                $scope.ngpostMMarks = $scope.Edu[0].MaxMarks14;
                $scope.ngpostMarksO = $scope.Edu[0].MarkObtains14;
                $scope.ngpostPercentage = $scope.Edu[0].Percentage14;
                $scope.antiRagging = $scope.Dues[0].ABCID == 0 ? '' : $scope.Dues[0].ABCID;
                //if ($scope.antiRagging.toString().length >= 12) {
                //    document.getElementById("antiRagging").disabled = true;
                //}
                console.log($scope.antiRagging);
            }

            $scope.courseList = d.data.CourseList;
            
            $('#loadR').hide();
        });
    }
    $scope.LoadDues();
    $scope.LoadDomain = function () {
        var Path = "/Home/GetDomain";
        var noP = "";
        var feeDo = myService.UserLogin(noP, Path);
        feeDo.then(function (d) {
            $scope.Domain = d.data;
            $scope.dd_companyDomain = "Domain";
        });
    },
        $scope.LoadSpecilizaton = function () {
            var Path = "/Home/GetSpecilizaton";
            var noP = "";
            var feeSp = myService.UserLogin(noP, Path);
            feeSp.then(function (d) {
                $scope.Specialization = d.data;
                //$scope.dd_companyDomain = "Domain";
            });
        },
        $scope.LoadPlacementQuestion = function () {
            var Path = "/Home/FeedbackPlacementQuestion";
            var noP = "";
            var feeDo = myService.UserLogin(noP, Path);
            feeDo.then(function (d) {
                $scope.feedbackdataAll = d.data;
            });
        },
        $scope.PlacementConsent = '';
    $scope.PlacementConsentClick = function (rVal) {
        $scope.PlacementConsent = rVal;
         $scope.feedbackdata =angular.copy($scope.feedbackdataAll.filter(x => x.FeedbackName == 'Placement ' + rVal));
    }
    $scope.Disability = "";
    $scope.isDisabilityUploaded = "No";
    $scope.DisabilityConsentClick = function (dVal) {
        $scope.Disability = dVal;
    }
    

    $scope.UploadDisability = function (fileid, fname) {
        
        if ($("#DisabilityType").val() == '') {
            alert('Please Select Disability Type First');
            $("#DisabilityType").focus();
            return;
        }
        if ($("#DisabilityPer").val() == '') {
            alert('Please Select Disability Percentage First');
            $("#DisabilityPer").focus();
            return;
        }
        if ($("#" + fileid).val() == '') {
            alert('Please Upload Disability Certificate First');
            $("#" + fileid).focus();
            return;
        }
        var fileUpload = $("#" + fileid).get(0);
        var files = fileUpload.files;
        var test = new FormData();
        for (var i = 0; i < files.length; i++) {
            test.append(files[i].name, files[i]);
        }

        $.ajax({
            url: '/ImageUpload.ashx?type=Disability$' + fname + "$" + $("#DisabilityType").val() + "$" + $("#DisabilityPer").val(),
            type: 'POST',
            data: test,
            cache: false,
            contentType: false,
            processData: false,
            success: function (file) {
                console.log(file);
                $scope.isDisabilityUploaded = "Yes";
                $scope.Disability = "Yes";
                $('#' + fileid).val("");
                $("#DisabilityType").val("");
                $("#DisabilityPer").val("");
                $scope.$apply();
                alert("Disability Certificate Uploaded Successfully");
            },
            error: function (err) {
                console.log(err);
                $scope.isDisabilityUploaded = "Yes";
                $scope.Disability = "Yes";
                $('#' + fileid).val("");
                $("#DisabilityType").val("");
                $("#DisabilityPer").val("");
                $scope.$apply();
                alert("Disability Certificate Uploaded Successfully");
            }
        });
    }

    $scope.CheckBeforeLockRegistration = function () {

        $scope.spText = "";
        $scope.spValue = "";
        if ($("#antiRagging").val() == "") {
            sweetAlert("Alert", "Please Specify ABC ID (Academic Bank Of Credits)");
            $("#antiRagging").focus();
            return false;
        }
        if ($("#antiRaggingRefNo").val() == "") {
            sweetAlert("Alert", "Please Specify Anti-Ragging Undertaking Reference No");
            $("#antiRaggingRefNo").focus();
            return false;
        }
        if ($scope.Edu[0].CheckUpTo >= 1) {
            if ($("#txt_10Stream").val() == "") {
                sweetAlert("Alert", "Please Specify Your 10th Stream");
                $("#txt_10Stream").focus();
                return false;
            }
            if ($("#txt_10board").val() == "") {
                sweetAlert("Alert", "Please Select Your 10th Board");
                $("#txt_10board").focus();
                return false;
            }
            if ($("#txt_10Year").val() == "") {
                sweetAlert("Alert", "Please Select Your 10th Passing Year");
                $("#txt_10Year").focus();
                return false;
            }
            if ($("#txt_10Subject").val() == "") {
                sweetAlert("Alert", "Please Specify Your 10th Subjects");
                $("#txt_10Subject").focus();
                return false;
            }
            if ($("#txt_10Year").val() != "") {
                if ($("#txt_10MMarks").val() == "") {
                    sweetAlert("Alert", "Please Specify Your 10th Max Marks");
                    $("#txt_10MMarks").focus();
                    return false;
                }
                if ($("#txt_10MarksO").val() == "") {
                    sweetAlert("Alert", "Please Specify Your 10th Obtained Marks");
                    $("#txt_10MarksO").focus();
                    return false;
                }
                if (parseInt($("#txt_10MMarks").val()) <= 100) {
                    sweetAlert("Alert", "Your 10th Max Marks Can Not Be Less Than 100");
                    $("#txt_10MMarks").focus();
                    return false;
                }
                if (parseInt($("#txt_10MarksO").val()) <= 100) {
                    sweetAlert("Alert", "Your 10th Obtained Marks Can Not Be Less Than 100");
                    $("#txt_10MarksO").focus();
                    return false;
                }
                if ($("#txt_10Percentage").val() == "") {
                    sweetAlert("Alert", "Please Specify Your 10th Percentage");
                    $("#txt_10Percentage").focus();
                    return false;
                }
                if (parseInt($("#txt_10Percentage").val()) > 100) {
                    sweetAlert("Alert", "Sorry! Your 10th Percentage Can Not Be  > 100 ");
                    $("#txt_10Percentage").focus();
                    return false;
                }
            }
        }
        if ($scope.Edu[0].CheckUpTo >= 2) {
            if ($("#txt_12Stream").val() == "") {
                sweetAlert("Alert", "Please Specify Your 12th Stream");
                $("#txt_12Stream").focus();
                return false;
            }
            if ($("#txt_12board").val() == "") {
                sweetAlert("Alert", "Please Select Your 12th Board");
                $("#txt_12board").focus();
                return false;
            }
            if ($("#txt_12Year").val() == "") {
                sweetAlert("Alert", "Please Select Your 12th Passing Year");
                $("#txt_12Year").focus();
                return false;
            }
            if ($("#txt_12Subject").val() == "") {
                sweetAlert("Alert", "Please Specify Your 12th Subjects");
                $("#txt_12Subject").focus();
                return false;
            }
            if ($("#txt_12Year").val() != "") {
                if ($("#txt_12MMarks").val() == "") {
                    sweetAlert("Alert", "Please Specify Your 12th Max Marks");
                    $("#txt_12MMarks").focus();
                    return false;
                }
                if ($("#txt_12MarksO").val() == "") {
                    sweetAlert("Alert", "Please Specify Your 12th Obtained Marks");
                    $("#txt_12MarksO").focus();
                    return false;
                }
                if (parseInt($("#txt_12MMarks").val()) <= 100) {
                    sweetAlert("Alert", "Your 12th Max Marks Can Not Be Less Than 100");
                    $("#txt_12MMarks").focus();
                    return false;
                }
                if (parseInt($("#txt_12MarksO").val()) <= 100) {
                    sweetAlert("Alert", "Your 12th Obtained Marks Can Not Be Less Than 100");
                    $("#txt_12MarksO").focus();
                    return false;
                }
                if ($("#txt_12Percentage").val() == "") {
                    sweetAlert("Alert", "Please Specify Your 12th Percentage");
                    $("#txt_12Percentage").focus();
                    return false;
                }
                if (parseInt($("#txt_12Percentage").val()) > 100) {
                    sweetAlert("Alert", "Sorry! Your 12th Percentage Can Not Be  > 100 ");
                    $("#txt_12Percentage").focus();
                    return false;
                }
            }
        }
        if ($scope.Edu[0].CheckUpTo >= 3) {
            if ($("#txt_13Stream").val() == "") {
                sweetAlert("Alert", "Please Specify Your Graduation Stream");
                $("#txt_13Stream").focus();
                return false;
            }
            if ($("#txt_13board").val() == "") {
                sweetAlert("Alert", "Please Select Your Graduation Board");
                $("#txt_13board").focus();
                return false;
            }
            if ($("#txt_13Year").val() == "") {
                sweetAlert("Alert", "Please Select Your Graduation Passing Year");
                $("#txt_13Year").focus();
                return false;
            }
            if ($("#txt_13Subject").val() == "") {
                sweetAlert("Alert", "Please Specify Your Graduation Subjects");
                $("#txt_13Subject").focus();
                return false;
            }
            if ($("#txt_13Year").val() != "") {
                if ($("#txt_13MMarks").val() == "") {
                    sweetAlert("Alert", "Please Specify Your Graduation Max Marks");
                    $("#txt_13MMarks").focus();
                    return false;
                }
                if ($("#txt_13MarksO").val() == "") {
                    sweetAlert("Alert", "Please Specify Your Graduation Obtained Marks");
                    $("#txt_13MarksO").focus();
                    return false;
                }
                if (parseInt($("#txt_13MMarks").val()) <= 100) {
                    sweetAlert("Alert", "Your Graduation Max Marks Can Not Be Less Than 100");
                    $("#txt_13MMarks").focus();
                    return false;
                }
                if (parseInt($("#txt_13MarksO").val()) <= 100) {
                    sweetAlert("Alert", "Your Graduation Obtained Marks Can Not Be Less Than 100");
                    $("#txt_13MarksO").focus();
                    return false;
                }
                if ($("#txt_13Percentage").val() == "") {
                    sweetAlert("Alert", "Please Specify Your Graduation Percentage");
                    $("#txt_13Percentage").focus();
                    return false;
                }
                if (parseInt($("#txt_13Percentage").val()) > 100) {
                    sweetAlert("Alert", "Sorry! Your Graduation Percentage Can Not Be  > 100 ");
                    $("#txt_13Percentage").focus();
                    return false;
                }
            }
        }
        if ($scope.Edu[0].CheckUpTo >= 4) {
            if ($("#txt_14Stream").val() == "") {
                sweetAlert("Alert", "Please Specify Your Post Graduation Stream");
                $("#txt_14Stream").focus();
                return false;
            }
            if ($("#txt_14board").val() == "") {
                sweetAlert("Alert", "Please Select Your Post Graduation Board");
                $("#txt_14board").focus();
                return false;
            }
            if ($("#txt_14Year").val() == "") {
                sweetAlert("Alert", "Please Select Your Post Graduation Passing Year");
                $("#txt_14Year").focus();
                return false;
            }
            if ($("#txt_14Subject").val() == "") {
                sweetAlert("Alert", "Please Specify Your Post Graduation Subjects");
                $("#txt_14Subject").focus();
                return false;
            }
            if ($("#txt_14Year").val() != "") {
                if ($("#txt_14MMarks").val() == "") {
                    sweetAlert("Alert", "Please Specify Your Post Graduation Max Marks");
                    $("#txt_14MMarks").focus();
                    return false;
                }
                if ($("#txt_14MarksO").val() == "") {
                    sweetAlert("Alert", "Please Specify Your Post Graduation Obtained Marks");
                    $("#txt_14MarksO").focus();
                    return false;
                }
                if (parseInt($("#txt_14MMarks").val()) <= 100) {
                    sweetAlert("Alert", "Your Post Graduation Max Marks Can Not Be Less Than 100");
                    $("#txt_14MMarks").focus();
                    return false;
                }
                if (parseInt($("#txt_14MarksO").val()) <= 100) {
                    sweetAlert("Alert", "Your Post Graduation Obtained Marks Can Not Be Less Than 100");
                    $("#txt_14MarksO").focus();
                    return false;
                }
                if ($("#txt_14Percentage").val() == "") {
                    sweetAlert("Alert", "Please Specify Your Post Graduation Percentage");
                    $("#txt_14Percentage").focus();
                    return false;
                }
                if (parseInt($("#txt_14Percentage").val()) > 100) {
                    sweetAlert("Alert", "Sorry! Your Post Graduation Percentage Can Not Be  > 100 ");
                    $("#txt_14Percentage").focus();
                    return false;
                }
            }
        }
        if ($scope.Dues[0].Specelization == "YES") {
            for (var i = 0; i < $scope.Specialization.length; i++) {
                if ($("#dd_speciali_" + i).val() == "") {
                    sweetAlert("Alert", "Please Provide Complete Details For Additional Details...");
                    $("#dd_speciali_" + i).focus();
                    return false;
                } else {
                    $scope.spText = $scope.spText + $("#p_" + i).text() + "#";
                    $scope.spValue = $scope.spValue + $("#dd_speciali_" + i).val() + "#";
                }
            }
        }
        if ($scope.Dues[0].TraningVisible == "YES") {
            if ($("#txt_projectTitle").val() == "") {
                sweetAlert("Alert", "Please Enter Project Title");
                $("#txt_projectTitle").focus();
                return false;
            }
            if ($scope.dd_companyDomain == "Domain") {
                sweetAlert("Alert", "Please Select Company Domain");
                return false;
            }
            if ($("#myfrom").val() == "") {
                sweetAlert("Alert", "Please Select Traning Period");
                $("#myfrom").focus();
                return false;
            }
            if ($("#txt_companyName").val() == "") {
                sweetAlert("Alert", "Please Enter Company Name");
                $("#txt_companyName").focus();
                return false;
            }
            if ($("#txt_companyAdd").val() == "") {
                sweetAlert("Alert", "Please Enter Company Address");
                $("#txt_companyAdd").focus();
                return false;
            }
            if ($("#txt_ContactPerson").val() == "") {
                sweetAlert("Alert", "Please Enter Contact Person Name Of Company");
                $("#txt_ContactPerson").focus();
                return false;
            }
            if ($("#txt_contactEmail").val() == "") {
                sweetAlert("Alert", "Please Enter Contact Email Of Company");
                $("#txt_contactEmail").focus();
                return false;
            }
            if ($("#cmpContact").val() == "") {
                sweetAlert("Alert", "Please Enter Contact Number Of Company");
                $("#cmpContact").focus();
                return false;
            }
            if ($('#postedFile').get(0).files.length === 0) {
                sweetAlert("Alert", "Attach Letter Scan Copy(.pdf)");
                return false;
            }
            if ($scope.Checkbox1 == "NO" || $scope.Checkbox1 == undefined) {
                sweetAlert("Alert", "Please Check In Agreement");
                return false;
            }

            //else {
            //    $scope.fileName = $('#postedFile').get(0).files[0].name;
            //    FileUploadToServer();
            //}
        }

        if ($scope.PlacementConsent == '' && $scope.Dues[0].PlacementConsent == 'YES') {
            sweetAlert("Alert", "Please Mention Placement Consent");
            return;
        }
        var qestionPending = "Yes";
        if ($scope.Dues[0].PlacementConsent == 'YES') {
            var cnt = 0;
            var ans = "";
            for (i = 0; i < $scope.feedbackdata.length; i++) {
                for (j = 0; j < parseInt($('#quescount_' + i).text()); j++) {
                    var id = $scope.feedbackdata[cnt].id;

                    if ($scope.feedbackdata[cnt].AnswerType == "Radio") {
                        ans = $("input[name='G" + i + "Q" + j + "']:checked").val();
                        if (ans) {

                        }
                        else {
                            sweetAlert('Alert', 'Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                            var v = document.getElementsByName("G" + i + "Q" + j + "");
                            if (v != null) {
                                v[0].focus();
                            }
                            qestionPending = "No";
                            return false;
                        }
                    }
                    if ($scope.feedbackdata[cnt].AnswerType == "Check") {
                        var CheckValue = [];
                        $.each($("input[name='G" + i + "Q" + j + "']:checked"), function () {
                            CheckValue.push($(this).val());
                        });
                        ans = CheckValue.join(",");
                        if (ans == "") {
                            sweetAlert('Alert', 'Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                            var v = document.getElementsByName("G" + i + "Q" + j + "");
                            if (v != null) {
                                v[0].focus();
                            }
                            qestionPending = "No";
                            return false;
                        }

                    }
                    if ($scope.feedbackdata[cnt].AnswerType == "Text") {
                        ans = ($("#G" + i + "Q" + j + "I" + 0).val())
                        if (ans == "") {
                            sweetAlert('Alert', 'Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                            $("#G" + i + "Q" + j + "I" + 0).focus();
                            qestionPending = "No";
                            return false;
                        }
                    }
                    if ($scope.feedbackdata[cnt].AnswerType == "List") {

                        ans = ($("#G" + i + "Q" + j + "I" + 0).val())
                        if (ans == "? undefined:undefined ?") {
                            sweetAlert('Alert', 'Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                            $("#G" + i + "Q" + j + "I" + 0).focus();
                            qestionPending = "No";
                            return false;
                        }
                    }
                    if ($scope.feedbackdata[cnt].AnswerType == "Rank") {
                        ans = $("#G" + i + "Q" + j + "R").val();
                        if (ans == "") {
                            sweetAlert('Alert', 'Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                            $("#G" + i + "Q" + j + "R").focus();
                            qestionPending = "No";
                            return false;
                        }
                    }
                    //str += id + "~" + $scope.feedbackdata[cnt].Question + "~" + ans + "~" + $scope.feedbackdata[cnt].GroupName + "~" + $scope.feedbackdata[cnt].MaxPoint + "#";

                    $scope.feedbackdata[cnt].Answer = ans;
                    $scope.answerList.push($scope.feedbackdata[cnt]);

                    cnt++;

                }
            }
        }
        if (qestionPending == "No") {
            return false;
        }

        if ($scope.Disability == "" && $scope.Dues[0].IsDisability == '') {
            sweetAlert("Alert", "Please Mention Disability Status");
            return false;
        }
        else {
            if ($scope.Dues[0].IsDisability != null && $scope.Dues[0].IsDisability != '' && $scope.Dues[0].IsDisability != undefined)
                $scope.Disability = $scope.Dues[0].IsDisability;
        }

        if ($scope.StudingConsent == "") {
            sweetAlert("Alert", "Please Mention Has Your Relative Studied Or Is Currently Studying At GLA University ?");
            return false;
        }
        if ($scope.StudingConsent == "Yes") {
            if ($scope.relativeList.length == 0) {
                sweetAlert("Alert", "Please mention `Has your relative studied or is currently studying at GLA University` details...");
                return false;
            }
            else {
                if ($scope.relativeList.filter(x => x.Category == 'Relative Student Details').length == 0) {
                    sweetAlert("Alert", "Please Add Relative Student Details First");
                    return false;
                }
            }
        }

        if ($scope.AlumniConsent == "") {
            sweetAlert("Alert", "Please Mention Are You An Alumni Of GLA University ?");
            return false;
        }
        if ($scope.AlumniConsent == "Yes") {
            if ($scope.relativeList.length == 0) {
                sweetAlert("Alert", "Please mention `Are you an alumnus or a pass-out of GLA University` details...");
                return false;
            }
            else {
                if ($scope.relativeList.filter(x => x.Category == 'Alumni Details').length == 0) {
                    sweetAlert("Alert", "Please Add Your Previous University Roll Number Details First");
                    return false;
                }
            }
        }

        if ($scope.Checkbox1 != "YES") {
            sweetAlert("Alert", "Please Accept Terms And Conditions For Academic Registration ...");
            return false;
        }

        return true;
    }

    $scope.Submit = function () {

        if ($scope.isParentOtpRequired) {
            if ($('#txt_otp').val() == '') {
                sweetAlert("Alert", "Please Mention Parents OTP ...");
                $('#txt_otp').focus();
                return false;
            }

            var Path = "/NewAdmission/ValidatePushParentOtp";
            var User = { 'otp': $('#txt_otp').val() };
            var getData = myService.UserLogin(User, Path);
            getData.then(function success(d) {
                if (d.data.Status == "Success") {
                    $scope.IsParentOtpValidate = "Yes";
                }
                else {
                    swal("Alert", d.data.Message);
                    return;
                }

            }, function error(d) {
                console.log(d);
                return;
            });
        }

        if ($scope.CheckBeforeLockRegistration()) {
            swal({
                title: "Are You Sure For Academic Registration ?",
                text: "",
                icon: "warning",
                buttons: true,
                dangerMode: true,
            })
                .then((willDelete) => {
                    if (willDelete) {
                        $("#loadR").show();
                        var Path = "/Home/LockRegistration";
                        var User1 = {
                            SpelizationText: $scope.spText,
                            SpelizationValue: $scope.spValue,
                            ProjectTitle: $scope.txt_projectTitle,
                            CompanyDomain: $scope.dd_companyDomain,
                            TFrom: $("#myfrom").val(),
                            TTo: $("#myto").val(),
                            CompanyName: $("#txt_companyName").val(),
                            CompanyAddress: $("#txt_companyAdd").val(),
                            ContactPerson: $("#txt_ContactPerson").val(),
                            ContactEmail: $("#txt_contactEmail").val(),
                            ContactNumber: $("#cmpContact").val(),
                            ABCID: $("#antiRagging").val(),
                            AntiRaggingRefNo: $("#antiRaggingRefNo").val(),
                            feedbackStudents: $scope.feedbackdata,
                            PlacementConsent: $scope.PlacementConsent,
                            IsDisability: $scope.Disability,
                            EFile_No: $scope.Dues[0].EFile_No,
                        };
                        var reg = myService.UserLogin(User1, Path);
                        reg.then(function (d) {
                            if (d.data.indexOf('Sorry') != -1) {
                                sweetAlert("Alert", d.data);
                                $("#loadR").hide();
                                return;
                            }
                            else {
                                if ($scope.Dues[0].TraningVisible == "YES") {
                                    $scope.fileName = $('#postedFile').get(0).files[0].name;
                                    FileUploadToServer();
                                    setTimeout(function () {
                                        window.location = "/Home/ValidedStudentPage?Type=" + d.data;
                                    }, 2000);

                                }
                                else {
                                    window.location = "/Home/ValidedStudentPage?Type=" + d.data;
                                }
                            }
                        });
                    }
                });
        }
       
    }

    $scope.relativeList = [];
    $scope.GetRelativeStudingConsent = function () {
        var Path = "/Home/GetRelativeStuding";
        var noP = "";
        var feeDo = myService.UserLogin(noP, Path);
        feeDo.then(function (d) {
            $scope.relativeList = d.data.list;
            if ($scope.relativeList.length > 0) {
                if ($scope.relativeList.filter(x => x.Category == 'Relative Student Details').length > 0) {
                    $scope.StudingConsent = "Yes";
                }
                if ($scope.relativeList.filter(x => x.Category == 'Alumni Details').length > 0) {
                    $scope.AlumniConsent = "Yes";
                }
            }
        });
    };
    $scope.GetRelativeStudingConsent();
    $scope.AddRelativeStudingConsent = function () {
        if ($('#reName').val() == '') {
            alert("Please Mention Relative Student Name");
            $('#reName').focus();
            return false;
        }
        if ($('#relCourse').val() == '') {
            alert("Please Select Relative Student Course");
            $('#relCourse').focus();
            return false;
        }
        if ($('#refatherName').val() == '') {
            alert("Please Mention Relative Student's Father Name");
            $('#refatherName').focus();
            return false;
        }
        if ($('#refContactNo').val() == '') {
            alert("Please Mention Relative Student Contact Number");
            $('#refContactNo').focus();
            return false;
        }

        if (confirm('Are You Sure Add This Relative Students Details?')) {
            var Path = "/Home/AddRelativeStuding";
            var User1 = {
                Name: $('#reName').val(),
                CourseCode: $('#relCourse').val(),
                FatherName: $('#refatherName').val(),
                ContactNo: $('#refContactNo').val(),
                Tag: $('#relCourse option:selected').text(),
                Category: 'Relative Student Details', 
            };
            var reg = myService.UserLogin(User1, Path);
            reg.then(function (d) {
                if (d.data.Status == "Success") {
                    alert("Relative Student Details Added Successfully");
                    $('#reName').val('');
                    $('#relCourse').val('');
                    $('#refatherName').val('');
                    $('#refContactNo').val('');
                    $scope.GetRelativeStudingConsent();
                } else {
                    alert(d.data.Message);
                }
            });
        }
    }
    $scope.DeleteRelativeStudingConsent = function (id) {
        if (confirm('Are You Sure Delete This Relative Details?')) {
            var Path = "/Home/AddRelativeStuding";
            var User1 = {
                Id: id,
                Category: 'Delete Relative Student Details',
            };
            var reg = myService.UserLogin(User1, Path);
            reg.then(function (d) {
                if (d.data.Status == "Success") {
                    alert("Record Deleted Successfully");
                    
                    $scope.GetRelativeStudingConsent();
                } else {
                    alert(d.data.Message);
                }
            });
        }
    }

    $scope.ValidateAlumniDetails = function () {
        if ($('#alumniRollNo').val() == '') {
            alert("Please Mention Previous University Roll No");
            $('#alumniRollNo').focus();
            return false;
        }
        var Path = "/Home/AddRelativeStuding";
        var User1 = {
            Id: $('#alumniRollNo').val(),
            Category: 'Validate University Roll No',
        };
        var reg = myService.UserLogin(User1, Path);
        reg.then(function (d) {
            if (d.data.Status == "Success") {
                $scope.GetRelativeStudingConsent();
            } else {
                alert(d.data.Message);
            }
        });
    }

    $scope.PushParentOtp = function () {

        if ($scope.CheckBeforeLockRegistration()) {
            if ($scope.Checkbox1 != "YES") {
                sweetAlert("Alert", "Please Accept Terms And Conditions For Academic Registration ...");
                return false;
            }
            swal({
                title: "Are you sure to validate yourself ?",
                text: "",
                icon: "warning",
                buttons: true,
                dangerMode: true,
            })
                .then((willDelete) => {
                    if (willDelete) {

                        var Path = "/NewAdmission/PushParentOtp";
                        var User = {};
                        var getData = myService.UserLogin(User, Path);
                        getData.then(function success(d) {
                            if (d.data.Status == "Success") {
                                $scope.ShowValidateByParentOtpPanel = "Yes";
                            }
                            else {
                                swal("Alert", d.data.Message);
                            }

                        }, function error(d) {
                            console.log(d);
                        });

                    }
                });
        }
    }
});

function FileUploadToServer() {
    $.ajax({
        url: '/ImageUpload.ashx?type=Registration',
        type: 'POST',
        data: new FormData($('form')[0]),
        cache: false,
        contentType: false,
        processData: false,
        success: function (file) {
            
            $('#postedFile').val("");
        }
    });
}

function ValidateSize(file) {
    var fileName = document.getElementById(file.id).value.toLowerCase();
    if (!fileName.endsWith('.pdf')) {
        alert('Please upload pdf file only.');
        $(file).val('');
        return false;
    }
    var FileSize = file.files[0].size / 1024 / 1024; // in MB
    if (FileSize > 10) {
        alert('Your File Should Not Larger Than 10 MB');
        $(file).val(''); //for clearing with Jquery
        return false;
    }
}