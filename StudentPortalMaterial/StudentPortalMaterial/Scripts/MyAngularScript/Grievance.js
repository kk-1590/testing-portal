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
app.controller("grievenceCtrl", function ($scope, myService) {
    $scope.place = [];
    $scope.type = [];
    $scope.from = [];
    $scope.subtype = [];
    $scope.details = [];
    $scope.ftype = "All";
    $scope.hostel="";
    var Path = "/MyAccount/GetGrievanceBasic";
    User = "";
    var getData = myService.UserLogin(User, Path);
    getData.then(function (d) {
        $scope.place = d.data.place;
        $scope.type = d.data.type;
        $scope.hostel = d.data.hostel;

    }),

        $scope.locationType_change = function () {
            if ($scope.cmp_from != 'Fee') {
                if ($scope.locationType == 'Hostel') {
                    $("#location").hide();
                    $("#hostelDetail").show();
                    $scope.hostelDetail = $scope.hostel.split('#')[0];
                    $scope.cmp_roomno = $scope.hostel.split('#')[1];
                }

                else {
                    $scope.cmp_roomno = "";
                    $scope.location = "";
                    $("#location").show();
                    $("#hostelDetail").hide();
                }
            }
        }
    $scope.SetRoomIfFee = function () {
        if ($scope.cmp_from == 'Fee') {
            $scope.cmp_roomno = '101';
            $scope.locationType = 'Academic Block';
            $scope.location = $scope.type[0];
        }
    }

    $scope.GetTagline = function (list, x, y, z) {
        if (IsNullOrEmpty(list) || IsNullOrEmpty(x) || IsNullOrEmpty(y) || IsNullOrEmpty(z) || list.length <= 0) {
            return "";
        }
        const data = list.filter(dt => dt.Text == x && dt.SubText == y && dt.Value == z);
        if (data.length > 0) {
            return data[0].Tagline;
        }
        return "";
    }

    function IsNullOrEmpty(str) {
        return str == undefined || str == null || str == "" || str == " ";
    }
    $scope.typeChange = function () {
        $scope.ftype = "All";
        var Path = "/MyAccount/GrievanceTypeChange";
        User = {
            Text: $scope.cmp_type,
        };
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.subtype = d.data;
        })
    }
    $scope.submit = function () {
        var extension = "";
        if ($("#cmp_from").val() == "") {
            alert("Please Select Complaint Area");
            $("#cmp_from").focus();
            return false;
        }
        if ($("#cmp_place").val() == "") {
            alert("Please Select Complaint Related To");
            $("#cmp_place").focus();
            return false;
        }
        if ($("#cmp_req").val() == "") {
            alert("Please Select Grievance Priority");
            $("#cmp_req").focus();
            return false;
        }
        if ($("#cmp_type").val() == "")
        {
            alert("Please Select Complaint Type");
            $("#cmp_type").focus();
            return false;
        }

        if ($("#locationType").val() == "") {
            alert("Please Select Loaction Type");
            $("#locationType").focus();
            return false;
        }
        if ($("#locationType").val() == "Academic Block") {
            if ($("#location").val() == "") {
                alert("Please Select Location");
                $("#location").focus();
                return false;
            }
            if ($("#cmp_roomno").val() == "") {
                alert("Please Enter Room No ");
                $("#cmp_roomno").focus();
                return false;
            }
        }
        if ($("#cmp_remark").val() == "") {
            alert("Please Select Grievance Details");
            $("#cmp_remark").focus();
            return false;
        }
        if ($("#myFile").val() != "") {
            var fileName = $("#myFile").val().toString().split('.');
            extension = fileName[fileName.length - 1];
        }
        if (confirm("Are you sure to lodge this Grievance ?")) {
            var Path = "/MyAccount/GrievanceSubmit";
            User = {
                from: $("#cmp_from").val(),
                place: $("#cmp_place").val(),
                roomno: $("#cmp_roomno").val(),
                req: $("#cmp_req").val(),
                type: $("#cmp_type").val(),
                locationType: $("#locationType").val(),
                remark: $("#cmp_remark").val(),
                location: $scope.locationType=='Hostel'?$("#hostelDetail").val() :$("#location").val(),
                ext: extension,
                hostel: $scope.hostel,
            };
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d) {
                if (d.data.toString().indexOf("OK#") != -1)
                {
                    if ($("#myFile").val() != "")
                    {
                        $scope.FileUploadToServer(d.data.toString().split('#')[1]);
                    }
                    //$scope.GetDetails();
                    swal("Success", "Your grievance registered successfully .We will contact soon.", "success");
                    
                    $("#cmp_from").val("");
                    $("#cmp_place").val("");
                    $("#cmp_roomno").val("");
                    $("#cmp_req").val("");
                    $("#cmp_type").val("");
                    $("#locationType").val("");
                    $("#cmp_remark").val("");
                    //$("#myFile").val("");
                    $("#location").val("");
                    $("#hostelDetail").val();
                } else {
                    alert(d.data);
                }
            })
        }
    }
    $scope.GetDetails = function () {
        var Path = "/MyAccount/GetGrievanceDetails";
        User = "";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.details = d.data;
            setTimeout(function () {
                angular.forEach($scope.details, function (v, key) {
                    if (v.feedbackStatus == 'Not Completed') {
                        $('#feedback_' + key).val(v.feedbackStatus);
                        $('#txt_' + key).val(v.studentfeedback);
                        console.log(v.studentfeedback);
                    }

                });
            }, 1000)
           
            $("#load").hide();
            //console.log($scope.details);
        })
    }
    $scope.GetDetails();

    $scope.rat =1;
    $scope.getSelectedRating = function (rating)
    {
        $scope.rat = rating;
    }
    $scope.submitfeedback = function (indx)
    {
        if ($("#feedback_" + indx).val() == "") {
            alert("Please Select Feedback Status");
            $("#feedback_" + indx).focus();
            return false;
        }
        if ($("#feedback_" + indx).val() == "Not Completed") {
            if ($("#txt_" + indx).val() == "" || $("#txt_" + indx).val() == " ") {
                alert("Please Mention Your Valuable Feedback");
                $("#txt_" + indx).focus();
                return false;
            }
        }
       
        var Path = "/MyAccount/GrievanceSubmitFeedback";
        User = {
            P1: $("#txt_" + indx).val(),
            P2: $scope.details[indx].id,
            P3: $scope.rat,
            P4: $("#feedback_" + indx).val()
        };
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.GetDetails();
            swal("Success", "Your valuable feedback submitted successfully", "success");
        })
    }
    $scope.ChatSubmit = function (indx)
    {
        if ($("#comment_" + indx).val() == "" || $("#comment_" + indx).val() == " ")
        {
            alert("Please Enter Comment");
            $("#comment_" + indx).focus();
            return false;
        }
        var Path = "/MyAccount/ChatComment";
        User = {
            P1: $("#comment_" + indx).val(),
            P2: $scope.details[indx].comId,
            P3: $scope.details[indx].status,
        };
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d)
        {
            var dtm = new Date();
            var strdt = ("0" + dtm.getDay()).slice(-2) + "-" + ("0" + dtm.getMonth()).slice(-2) + "-" + dtm.getFullYear() + " " + dtm.getHours() + ":" + dtm.getMinutes();
            var ind = $scope.details[indx].Comm.length;
            if (ind != 0)
            {
                $scope.details[indx].Comm.push({ "SendOn": strdt, "Code": $scope.details[indx].Comm[ind - 1].Code, "MsgFlag": "right", "Message": $("#comment_" + indx).val() });
            } else
            {
                $scope.details[indx].Comm.push({ "SendOn": strdt, "Code": "", "MsgFlag": "right", "Message": $("#comment_" + indx).val() });
            }

            $("#comment_" + indx).val("");
           //$scope.GetDetails();
        })
    }
    $scope.ResetChat = function (indx)
    {
        if ($scope.details[indx].notification != 0)
        {
            var Path = "/MyAccount/ResetGrievencaeOfficerChat";
            User = {
                P2: $scope.details[indx].comId
            };
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                $scope.details[indx].notification = 0;
            })
        }
    }
    $scope.addSpace = function (str)
    {
        //alert(str.length);
        var temp = "";
        if (str.length < 180)
        {
            for (var i = str.length; i < 180 ; i++)
            {
                temp = temp + "\xa0";
            }
        }
        //alert(temp.length);
        return str+temp;
    }
    $scope.FileUploadToServer = function (id)
    {
        var fileUpload = $("#myFile").get(0);
        var files = fileUpload.files;
        var test = new FormData();
        for (var i = 0; i < files.length; i++) {
            test.append(files[i].name, files[i]);
        }

        $.ajax({
            url: '/ImageUpload.ashx?type=Grievance_' + id,
            type: 'POST',
            data: test,
            contentType: false,
            processData: false,
            success: function (result)
            {
                $("#myFile").val("");
            },
            error: function (err) {
                alert(err.statusText);
            }
        });
    }
    $scope.openP = function (url) {
        openMyPayPopUp(url, 800, 400);
    }
});