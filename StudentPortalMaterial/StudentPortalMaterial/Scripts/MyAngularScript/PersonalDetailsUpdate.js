app.filter('trustAsHtml', ['$sce', function ($sce)
{
    return function (text)
    {
        return $sce.trustAsHtml(text);
    };
}]);
app.directive('number', function ()
{
    return {
        require: 'ngModel',
        restrict: 'A',
        link: function (scope, element, attrs, ctrl)
        {
            ctrl.$parsers.push(function (input)
            {
                if (input == undefined) return ''
                var inputNumber = input.toString().replace(/[^0-9.]/g, '');
                if (inputNumber != input)
                {
                    ctrl.$setViewValue(inputNumber);
                    ctrl.$render();
                }
                return inputNumber;
            });
        }
    };
});
app.controller("detailsUpCtrl", function ($scope, myService) {
    $scope.lbasic = [];
    $scope.lresident = [];
    $scope.paymentSucc = [];
    
    $scope.getPersonal = function ()
    {
        $scope.head = "CourseReg"; 
        var User = "";
        var Path = "/NewAdmission/GetStudentBasic";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d)
        {
            $scope.lbasic = d.data.list;
            //$scope.fname = $scope.lbasic[6].FirstName;
            //$scope.mname = $scope.lbasic[8].MiddleName;
            //$scope.lname = $scope.lbasic[7].LastName;
            $scope.category = $scope.lbasic[0].Category;
            //$scope.gender = $scope.lbasic[14].Gender;
            //$scope.dob = $scope.lbasic[10].DOB;
            $scope.smobile = $scope.lbasic[0].SMobile;
            $scope.fmobile = $scope.lbasic[0].FMobile;
            $scope.email = $scope.lbasic[0].SEmail;
            //$scope.faname = $scope.lbasic[9].FName;

            
            $scope.address1 = $scope.lbasic[0].Address1;
            $scope.address2 = $scope.lbasic[0].Address2;
            $scope.tehsil = $scope.lbasic[0].Tehsil;
            $scope.country = $scope.lbasic[0].Country;
            $scope.state = $scope.lbasic[0].State;
            $scope.district = $scope.lbasic[0].District;
            $scope.pin = $scope.lbasic[0].Pin;
            $scope.telephone = $scope.lbasic[0].Telephone;
            $scope.block = $scope.lbasic[0].Block;
            $scope.addtype = $scope.lbasic[0].AddType;
            $scope.branch = $scope.lbasic[0].Branch;
            $scope.course = $scope.lbasic[0].CourseT;
            $scope.studyMode = $scope.lbasic[0].Nature;
            $scope.mySem=$scope.lbasic[0].Semester;
            if ($scope.lbasic[0].SubCategory === "")
            {
                $scope.subcategory = "No";
            } else
            {
                $scope.subcategory = $scope.lbasic[0].SubCategory;
            }

            $scope.docList = d.data.docList;
            var chk = $scope.docList.filter(r=>r.On == '');
            if(chk.length==0){
                $scope.AllDocUploaded = "Yes";
            }
            
            $scope.addtypeChange();
           // $scope.GetBasicPaymentDetails();
        });
    }

    $scope.savePeronal = function ()
    {
      

        if ($scope.smobile == "")
        {
            alert("Please Enter Your Contact Number");
            $("#smobile").focus();
            return false;
        }
        if ($scope.smobile.length != 10)
        {
            alert("Please Enter Valid Contact Number");
            $("#smobile").focus();
            return false;
        }
        if ($scope.fmobile == "")
        {
            alert("Please Enter Father Contact Number");
            $("#fmobile").focus();
            return false;
        }
        if ($scope.fmobile.length != 10)
        {
            alert("Please Enter Valid Father Contact Number");
            $("#fmobile").focus();
            return false;
        }
        
        if ($scope.subcategory == "" || $scope.subcategory == undefined)
        {
            alert("Please Select Your Sub-Category");
            $("#subcategory").focus();
            return false;
        }
        if ($scope.address1 == "")
        {
            alert("Please Specify Your Corrospondance Address");
            $("#address1").focus();
            return false;
        }
        if ($scope.pin == "")
        {
            alert("Please Specify Corrospondance Pin Code");
            $("#pin").focus();
            return false;
        }
        if ($scope.pin.length != 6)
        {
            alert("Please Specify Valid Corrospondance Pin Code");
            $("#pin").focus();
            return false;
        }
        if ($scope.AllDocUploaded != "Yes")
        {
            alert("Please Upload Pending Documents");
            return;
        }
        if ($("#smobile").val() === $("#fmobile").val()) {
            $("#fmobile").focus();
            alert("Sorry! Student Contact No and Father Contact Number Is Same,Try Different");
            return;
        }
        var User = {
            SMobile: $scope.smobile,
            FMobile: $scope.fmobile,
            SEmail: $("#email").val(),
            SubCategory: $scope.subcategory == undefined ? "No" : $scope.subcategory,
            Address1: $("#address1").val(),
            Address2: $("#address2").val(),
            Pin: $("#pin").val(),
            Tehsil: $("#tehsil").val(),
            Block: $("#block").val(),
            Telephone: $("#telephone").val()
        };
        if (true) //confirm("Are You Sure To Save Your Personal Details ?")
        {
            var Path = "/NewAdmission/SavePersonalDetails";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                //alert("Personal Details Saved Successfully");
                $scope.GetBasicPaymentDetails();
                document.getElementById("next").click();
            });
        }
    }
    //$scope.getResidential = function ()
    //{
    //    $scope.head = "Residential Details";
    //    var User = "";
    //    var Path = "/NewAdmission/GetResidential";
    //    var getData = myService.UserLogin(User, Path);
    //    getData.then(function (d) {
    //        $scope.lresident = d.data;
    //        console.log($scope.lresident);
    //        $scope.address1 = $scope.lresident[0].Address1;
    //        $scope.address2 = $scope.lresident[0].Address2;
    //        $scope.tehsil = $scope.lresident[0].Tehsil;
    //        //$scope.country = $scope.lresident[0].Country;
    //        //$scope.state = $scope.lresident[0].State;
    //        //$scope.district = $scope.lresident[0].District;
    //        $scope.pin= $scope.lresident[0].Pin;
    //        $scope.telephone = $scope.lresident[0].Telephone;
    //        $scope.block = $scope.lresident[0].Block;
    //    });
    //}
    $scope.saveResidential = function () {
        if ($("#address1").val() == "") {
            alert("Please Specify Your Corrospondance Address");
            $("#address1").focus();
            return false;
        }
        if ($("#pin").val() == "") {
            alert("Please Specify Corrospondance Pin Code");
            $("#pin").focus();
            return false;
        }
        if ($("#pin").val().length != 6) {
            alert("Please Specify Valid Corrospondance Pin Code");
            $("#pin").focus();
            return false;
        }
        if (confirm("Are You Sure To Update Residential Details ?"))
        {
            var User = {
                Address1: $("#address1").val(),
                Address2: $("#address2").val(),
                Pin: $("#pin").val(),
                Tehsil: $("#tehsil").val(),
                Block: $("#block").val(),
                Telephone: $("#telephone").val()
            };
            var Path = "/NewAdmission/SaveResidentialDetails";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                alert("Residential Details Save Successfully");
            });
        }
    }

    //Pay Now and Book Exam
    {
    //$scope.lbasic = [];
    $scope.lpay = [];
    $scope.blist = [];
    $scope.dlist = [];
    $scope.tlist = [];
    $scope.dchange = [];
    $scope.ptlist = [];
    $scope.docList = [];
    $scope.paymode = "Online";
    $scope.payable = 0;
    $scope.disAmt = 0;
    $scope.examfee = 0;
    $scope.AllDocUploaded = "No";
    //$scope.GetStudentBasic = function ()
    //{
    //    var User = "";
    //    var Path = "/NewAdmission/GetStudentBasic";
    //    var getData = myService.UserLogin(User, Path);
    //    getData.then(function (d)
    //    {
    //        $scope.lbasic = d.data;
    //        $scope.GetBasicPaymentDetails();
    //    });
    //}

    $scope.GetBasicPaymentDetails = function ()
    {
        var User = "";
        var Path2 = "/NewAdmission/GetBasicPayment";
        var getData2 = myService.UserLogin(User, Path2);
        getData2.then(function (d)
        {
            $scope.lpay = d.data.lpay;
            $scope.tlist = d.data.ltime;
            $scope.dlist = d.data.ldist;
            $scope.blist = d.data.blist;
            $scope.examfee = $scope.blist[0].ExamFee;

            var ed=d.data.EndExamDate;
            
            $scope.paymentSucc = $scope.lpay.filter(r=>r.PayStatus == 'Success');
            $scope.calAmmount();

            var today = new Date();
            var start2 = (today.getMonth() + 1) + "/" + today.getDate() + "/" + today.getFullYear();
            var end2 = ed.split('/')[0] + "/" + ed.split('/')[1] + "/" + ed.split('/')[2];
            var d_rangefrom_hostel2 = $('#examdate2').datepicker({
                startDate: start2,
                endDate: end2,
                toggleActive: true,
                autoclose: true,
                todayHighlight: true
            });
            
        });
    }

    $scope.GenerateCodeSMS = function ()
    {
        var User = {
            Text: $scope.lbasic[0].AppLink
        };
        var Path = "/NewAdmission/GenerateCodeSMS";
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d)
        {
            alert(d.data);
        }, function error(d)
        {
            alert("Sorry! Error During SMS Sending. Please Verify Internet Connection");
            console.log("Error in NewAddPayment -> GenerateCodeSMS Function");
        })
    }
    
    $scope.ValidateCouponCode = function ()
    {
        if (document.getElementById('couponcode').value.toString().length != 6)
        {
            alert('Sorry! Please Enter Valid 6 Digit Coupon Code First');
            document.getElementById('couponcode').focus();
            return false;
        }
        var User = {
            Text: $scope.couponcode
        };
        var Path = "/NewAdmission/ValidateCouponCode";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d)
        {
            if (d.data.toString() === "Ok")
            {
                $scope.disAmt = parseInt($scope.blist[0].DisAmt);
                $scope.calAmmount();
            }
            else
            {
                alert(d.data);
            }
        });
    }
    $scope.calAmmount = function ()
    {
        $scope.payable = parseInt($scope.examfee) - parseInt($scope.disAmt);
    }
    $scope.DistrictChange = function ()
    {
        var index = $scope.dlist.findIndex(record => record.Text === $("#dist option:selected").text());
        var User = {
            Value: $scope.dlist[index].Value,
            Text: $("#dist option:selected").text()
        };
        var Path = "/NewAdmission/ExamDistrictChange";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d)
        {
            $scope.dchange = d.data;
            $scope.examcenter = $scope.dchange[0].Text;
            //console.log($scope.dchange);
        });
    }
    $scope.Bookexam = function ()
    {
        if ($('#dist').val() == '') { alert('Please Select District of Exam'); $('#dist').focus(); return; }
        if ($('#dist').val() == '') { alert('Please Select Centre of Exam'); $('#examcenter').focus(); return; }
        if ($scope.dchange[0].Text == 'Admission Office')
        {
            if ($('#examdate2').val() == '') { alert('Please Select Date of Examination'); $('#examdate2').focus(); return; }
            if ($('#examTime').val() == '') { alert('Please Select Time of Examination'); $('#examTime').focus(); return; }
        }
        if (confirm("Are You Sure To Lock Your Examination Details?"))
        {
            var index = $scope.dlist.findIndex(record => record.Text === $("#dist option:selected").text());
            var User = {
                P1: $scope.dlist[index].Value,
                P2: $("#dist option:selected").text(),
                P3: $("#examcenter").val(),
                P4: $("#examdate2").val(),
                P5: $("#examTime").val(),
                P6: $scope.paymentSucc[0].RefNo
            };
            var Path = "/NewAdmission/BookExam";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                console.log(d.data);
                if (d.data.success == 'Yes')
                {
                    alert(d.data.value);
                    $scope.GetBasicPaymentDetails();
                } else if (d.data.type == 'MSG')
                {
                    alert(d.data.value);
                } else
                {
                    openMyPayPopUp(d.data.value, '', 0, 0);
                    window.location = "/FeeSubmit/RedirectRequest";
                }
            });
        }
    }
    $scope.Upload = function (type,index)
    {
        if (type == 'Photograph')
        {
            if ($("#file_"+index).val() == "") { alert('Please upload your photograph'); return;}
            if (confirm("Are You Sure To Upload This `Photograph` ?"))
            {
                $scope.FileUploadToServer('file_'+index, 'Photograph');
            }
        }
        else
        {
            if ($("#adhar_"+index).val() == "") { alert('Please upload your `Adhar Card`'); return; }
            if (confirm("Are You Sure To Upload This `Adhar Card` ?"))
            {
                $scope.FileUploadToServer('adhar_'+index, 'AdharCard');
            }
        }
    }
    $scope.OpenPic = function (url)
    {
        openMyPayPopUp(url,'',0,0);
    }
    $scope.FileUploadToServer=function(id, type)
    {
        var fileUpload ="";
        if (type == "AdharCard") fileUpload = $("#" + id).get(0);
        else fileUpload = $("#" + id).get(0);
        var files = fileUpload.files;
        var test = new FormData();
        for (var i = 0; i < files.length; i++)
        {
            test.append(files[i].name, files[i]);
        }
        $.ajax({
            url: "/ImageUpload.ashx?type=NewAdmission_" + type,
            type: 'POST',
            data: test,
            cache: false,
            contentType: false,
            processData: false,
            success: function (file)
            {
                $('#' + id).val("");
                if (type == 'Photograph')
                {
                    alert("Photo Graph Uploaded Successfully");
                } else
                {
                    alert("Adhar Card Uploaded Successfully");
                }
                $scope.getPersonal();
            }
        });
    }
    $scope.PayNow = function ()
    {
        var Path = "/NewAdmission/PayOtherDues";
        var noP ="";
        var feeSt = myService.UserLogin(noP, Path);
        feeSt.then(function success(d)
        {
            if (d.data.toString().indexOf("Ok:") != -1)
            {
                openMyPayPopUp(d.data.toString().replace("Ok:", ""), 0, 0);
                window.location = "/FeeSubmit/RedirectRequest";
            }
            else
            {
                swal("Alert", d.data);
            }
        }, function error(d)
        {
            console.log("Error in FeeSubmit -> otherDuesPayment Function");
        });
    }
   }
    //End Pay Now and Book Exam

    //Course Registration
    {
        $scope.lcourse = [];
        $scope.lpre = [];
        $scope.lbranch = [];
        $scope.lsem = [];
        $scope.lmin = [];
        $scope.ldis = [];
        $scope.lcat = [];
        $scope.lyear = [];
        $scope.lcatm = ["GEN", "OBC", "ST", "SC", "MIN"];
        $scope.lbasicCR = [];
        $scope.lboard = [];
        $scope.ElgMsg = "";
        $scope.Exam = "";
        $scope.rlx = "0";
        $scope.LoadFlag = 0;

        var yr = new Date().getFullYear();
        $scope.lyear.push("Awaited");
        for (var i = yr; i >= 1975; i--)
        {
            $scope.lyear.push(i);
        }
        var User = {
            Text: $scope.studyMode,
            Value: ""
        };
        $scope.LoadCourseRegDetails = function ()
        {
            var Path = "/NewAdmission/LoadBasic";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                $scope.lbasicCR = d.data.lb;
                $scope.lpre = d.data.lpre;
                $scope.Step = d.data.step;
                var navStep = parseInt($scope.Step);
                if ($scope.LoadFlag == 0)
                {
                    if (navStep == 2 || navStep == 1)
                    {
                        $scope.getPersonal();
                    }
                    if (navStep == 3 || navStep == 4)
                    {
                        $scope.getPersonal();
                        $scope.GetBasicPaymentDetails();
                    }
                    if (navStep != 1)
                    {
                        for (var i = 1; i < parseInt($scope.Step) ; i++)
                        {
                            document.getElementById("next").click();
                        }
                    }
                    $scope.LoadFlag = 1;
                }
                if ($scope.lpre.length == 0)
                {
                    $("#courseRegister").show();
                }
            });
        }
        $scope.LoadCourseRegDetails()
        $scope.studyModeChange = function ()
        {
            $scope.ElgMsg = "";
            $scope.lcat = [];
            $scope.lcourse = [];
            $scope.lbranch = [];
            $scope.lsem = [];
            $scope.lmin = [];
            $scope.ldis = [];
            $scope.lcat = [];

            var User = {
                Text: $scope.studyMode,
                Value: ""
            };
            var Path = "/NewAdmission/StudyModeChange";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                $scope.lcourse = d.data;
                $scope.course = "";
            });
        }
        $scope.courseChange = function ()
        {
            $scope.ElgMsg = "";
            $scope.lcat = [];
            $scope.lbranch = [];
            $scope.lsem = [];
            $scope.lmin = [];
            $scope.ldis = [];
            var User = {
                Text: $scope.studyMode,
                Value: $scope.course
            };
            var Path = "/NewAdmission/CourseChange";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                $scope.lbranch = d.data.lbranch;
                $scope.lsem = d.data.lsem;
                $scope.branch = $scope.lbranch[0];
                //if ($scope.lsem.length == 2) {
                //    $scope.addtype = $scope.lsem[1].Value;
                //}
            });
        }
        $scope.branchChange = function ()
        {
            $scope.ElgMsg = "";
            $scope.lsem = [];
            $scope.lmin = [];
            $scope.ldis = [];
            $scope.lcat = [];
            var User = {
                Type: $scope.studyMode,
                Course: $scope.course,
                Branch: $scope.branch
            };
            var Path = "/NewAdmission/BranchChange";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                $scope.lsem = d.data;
                if ($scope.lsem.length == 2)
                {
                    $scope.addtype = $scope.lsem[1].Value;
                    $scope.addtypeChange();
                }
            });
        }
        $scope.addtypeChange = function ()
        {
            //alert($scope.studyMode);
            $scope.ElgMsg = "";
            $scope.lmin = [];
            $scope.ldis = [];
            $scope.lcat = [];
            var User = {
                Type: $scope.studyMode,
                Course: $scope.course,
                Branch: $scope.branch,
                AddType: $scope.addtype,
                Semester:$scope.mySem,
            };
            var Path = "/NewAdmission/AddTypeChange";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                $scope.lmin = d.data;
                if ($scope.lmin.length == 2)
                {
                    $scope.minQua = $scope.lmin[1].Value;
                    $scope.minQualificationCh();
                }
            });
        }
        $scope.minQualificationCh = function ()
        {
            $scope.ElgMsg = "";
            $scope.lcat = [];
            $scope.ldis = [];
            $scope.lcat = [];
            var User = {
                Type: $scope.studyMode,
                Course: $scope.course,
                Branch: $scope.branch,
                AddType: $scope.addtype,
                MinQua: $scope.minQua,
                Semester: $scope.mySem,
            };
            var Path = "/NewAdmission/MinQualificationChange";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                $scope.ldis = d.data;
                if ($scope.ldis.length == 2)
                {
                    $scope.discipline = $scope.ldis[1].Value;
                    $scope.disciplineChange();
                }
            });
        }
        $scope.category = "";
        $scope.disciplineChange = function ()
        {
           
            $scope.lcat = [];
            $scope.ElgMsg = "";
            if ($scope.course != "" && $scope.branch != "" && $scope.addtype != "" && $scope.minQua != "" && $scope.discipline != "")
            {
                $scope.lcat = $scope.lcatm;
            }
        }
        $scope.categoryChange = function ()
        {
            var User = {
                Type: $scope.studyMode,
                Course: $scope.course,
                Branch: $scope.branch,
                AddType: $scope.addtype,
                MinQua: $scope.minQua,
                Category: $scope.category,
                Discipline: $scope.discipline,
                MinQuaText: $("#minQua option:selected").text(),
                Semester:$scope.mySem,
            };
            var Path = "/NewAdmission/CategoryChangeStep1";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d)
            {
                //console.log(d.data.ElgMsg);
                $scope.lboard = d.data.lboard;
                $scope.ElgMsg = d.data.ElgMsg;
                $scope.Exam = d.data.Exam;
                $scope.pcmPer = d.data.pcmPer;
                $scope.rlx = d.data.relaxPer;
            }, function error(d)
            {
                console.log(d.data);
            });
        }

        $scope.RegisterCourse = function ()
        {
            
            if ($scope.lpre.length > 0)
            {
                $scope.getPersonal();
                document.getElementById("next").click();
                return;
            }
            
            if (document.getElementById("studyMode").value == "")
            {
                alert("Please Select Study Mode");
                document.getElementById("studyMode").focus();
                return false;
            }
            if (document.getElementById("course").value == "")
            {
                alert("Please Select Course");
                document.getElementById("course").focus();
                return false;
            }
            if (document.getElementById("branch").value == "")
            {
                alert("Please Select Branch");
                document.getElementById("branch").focus();
                return false;
            }
            if (document.getElementById("addtype").value == "")
            {
                alert("Please Select Admission Type");
                document.getElementById("addtype").focus();
                return false;
            }
            if (document.getElementById("minQua").value == "")
            {
                alert("Please Select Minimum Qualification");
                document.getElementById("minQua").focus();
                return false;
            }
            if (document.getElementById("discipline").value == "")
            {
                alert("Please Select Course Discipline");
                document.getElementById("discipline").focus();
                return false;
            }
            if (document.getElementById("category").value == "")
            {
                alert("Please Select Your Cast Category");
                document.getElementById("category").focus();
                return false;
            }


            if (document.getElementById("board").value == "")
            {
                alert("Please Select Your " + $scope.Exam + " Board/University");
                document.getElementById("board").focus();
                return false;
            }
            if (document.getElementById("pyear").value == "")
            {
                alert("Please Select Your " + $scope.Exam + " Passing Year");
                document.getElementById("pyear").focus();
                return false;
            }
            if (document.getElementById("pyear").value != 'Awaited')
            {
                if (document.getElementById("Percentage").value == "")
                {
                    alert("Please Enter Your " + $scope.Exam + " Percentage");
                    document.getElementById("Percentage").focus();
                    return false;
                }
                if (parseFloat(document.getElementById("Percentage").value) >= 100)
                {
                    alert("Please Enter Your Valid " + $scope.Exam + " Percentage");
                    document.getElementById("Percentage").focus();
                    return false;
                }
                if ($scope.pcmPer == true)
                {
                    if (document.getElementById("PCM").value == "")
                    {
                        alert("Please Enter Your " + $scope.Exam + " PCM Percentage.\nPCM% = ((Physics+Chemistry+Math)/3)");
                        document.getElementById("PCM").focus();
                        return false;
                    }
                    if (parseFloat(document.getElementById("PCM").value) >= 100)
                    {
                        alert("Please Enter Your Valid " + $scope.Exam + " PCM Percentage");
                        document.getElementById("PCM").focus();
                        return false;
                    }
                }
                if ($scope.rlx != "0")
                    //Mathematics#2#per#pcm#5#0
                    var minper = $scope.discipline.toString().split('#')[2];
                var minpcmper = $scope.discipline.toString().split('#')[3];
                if (document.getElementById("category").value == "ST" || document.getElementById("category").value == "SC")
                {
                    if ($scope.rlx != "0" && $scope.rlx != "")
                    {
                        minper = (parseInt(minper) - parseInt($scope.rlx));
                        if (parseInt(minpcmper) > 5)
                        {
                            minpcmper = (parseInt(minpcmper) - parseInt($scope.rlx));
                        }
                    }
                }


                if (parseInt(document.getElementById("Percentage").value) != 0)
                {
                    if (parseFloat(document.getElementById("Percentage").value.trim()) < parseInt(minper))
                    {
                        alert('Sorry! Your Overall Percentage Can Not Be  < ' + minper);
                        document.getElementById("Percentage").focus();
                        return false;
                    }
                }
                if (parseFloat(document.getElementById("PCM").value.trim()) < parseFloat(minpcmper))
                {
                    alert('Sorry! Your 12th PCM Percentage Can Not Be  < ' + minpcmper);
                    document.getElementById("PCM").value = "";
                    document.getElementById("PCM").focus();
                    return false;
                }
            }
            if ($scope.discipline.toString().split('#')[2] != '' && $scope.discipline.toString().split('#')[2] != '0')
            {
                var myages = getAge($scope.lbasicCR[0].DOB);
                if (parseFloat(myages) < parseFloat($scope.lbasicCR[0].DOB))
                {
                    alert('Sorry! Your Age Can Not Be < ' + $scope.discipline.toString().split('#')[2] + " Yrs.");

                    return false;
                }
            }
            if (confirm('Are You Sure To Register Yourself In The Selected Course...')) 
            {
                var User = {
                    Type: $scope.studyMode,
                    Course: $scope.course,
                    Branch: $scope.branch,
                    AddType: $scope.addtype,
                    MinQua: $scope.minQua,
                    MinQuaText: $scope.Exam,
                    Category: $scope.category,
                    Discipline: $scope.discipline,
                    DisciplineText: $("#discipline option:selected").text(),
                    MinQuaText: $("#minQua option:selected").text(),
                    BoardUniversity: $("#board option:selected").text(),
                    PassingYear: $("#pyear option:selected").text(),
                    Percentage: $("#Percentage").val(),
                    PCMPercentage: $("#PCM").val(),
                    Semester: $scope.mySem,
                };
                var Path = "/NewAdmission/RegisterInCourse";
                var getData = myService.UserLogin(User, Path);
                getData.then(function (d)
                {
                    if (d.data.toString().indexOf("Ok") != -1)
                    {
                        alert('You Have Registered Yourself In `' + $scope.course + '` Successfully');
                        $scope.LoadCourseRegDetails();
                        $scope.getPersonal();
                        document.getElementById("next").click();
                        
                    }
                    else
                    {
                        alert(d.data);
                    }
                });
            }
        }
    }
    //End Of Course Registration
   
});

function calc2() {
    if (document.getElementById('txt_phy') != null)
    {
        var exp = '(' + document.getElementById(id1).value + '+' + document.getElementById(id2).value + '+' + document.getElementById(id3).value + ')/3';
        var ans = eval(exp);
        if (isNaN(ans) == false) {
            ans = ans.toFixed(2);
        }
        document.getElementById(id4).value = ans;



        if (document.getElementById('txt_phy') != null)
            document.getElementById('txt_ovrall_per').value = document.getElementById('txt_inter_per').value;
    }
}
function getAge(birth)
{
    var parts = birth.toString().split('/');
    var mydate = new Date(parts[2], parts[0] - 1, parts[1]);
    var today = new Date();
    var nowyear = today.getFullYear();
    var nowmonth = 12;
    var nowday = 31;

    var birthyear = mydate.getFullYear();
    var birthmonth = mydate.getMonth();
    var birthday = mydate.getDate();

    var age = nowyear - birthyear;
    var age_month = nowmonth - birthmonth;
    var age_day = nowday - birthday;

    if (age_month < 0 || (age_month == 0 && age_day < 0))
    {
        age = parseInt(age) - 1;
    }
    return (age);

}
function ValidateSize(file)
{

    var fileName = document.getElementById(file.id).value.toLowerCase();

    if ((fileName.endsWith('.JPG') || fileName.endsWith('.jpg')))
    {
    } else
    {
        alert('Please upload Image(.jpg) file only.');
        $(file).val('');
        return false;
    }
    var FileSize = file.files[0].size / 1024 / 1024; // in MB
    if (FileSize > 3)
    {
        alert('Your file should not larger than 3 MB');
        $(file).val(''); //for clearing with Jquery
        return false;
    }
}
function ValidatePdf(file)
{

    var fileName = document.getElementById(file.id).value.toLowerCase();

    if ((fileName.endsWith('.PDF') || fileName.endsWith('.pdf')))
    {
    } else
    {
        alert('Please upload .pdf file only.');
        $(file).val('');
        return false;
    }
    var FileSize = file.files[0].size / 1024 / 1024; // in MB
    if (FileSize > 3)
    {
        alert('Your file should not larger than 3 MB');
        $(file).val(''); //for clearing with Jquery
        return false;
    }
}

function dateChange()
{
    $.ajax({
        type: "POST",
        url: "/NewAdmission/ValidateDate",
        data: '{dt: "' + $("#examdate2").val() + '" }',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response)
        {
            if (response.toString() == "0")
            {

            } else
            {
                alert(response.responseText);
                $("#examdate2").val("");
            }
        },
        failure: function (response)
        {
            alert(response.responseText);
            $("#examdate2").val("");
        },
        error: function (response)
        {
            alert(response.responseText);
            $("#examdate2").val("");
        }
    });
}

function openMyPayPopUp(popUrl, reqType, w, h)
{

    var width = 0;
    var height = 0;
    var left = 0;
    var top = 0;
    if (w == 0)
    {
        width = screen.width;
        height = screen.height;
        left = 0;
        top = 0;
    }
    else
    {
        width = w;
        height = h;
        left = (screen.width - width) / 2;
        top = (screen.height - height) / 2;
    }
    var params = 'width=' + width + ', height=' + height;

    params += ', top=' + top + ', left=' + left;

    params += ', directories=no';

    params += ', fullscreen=no';

    params += ', addressbar = no';

    params += ', location=no';

    params += ', menubar=no';

    params += ', resizable=no';

    params += ', scrollbars=yes';

    params += ', titlebar = no';

    params += ', status=no';

    params += ', toolbar=no';

    var openWindow = window.open(popUrl, 'Payment', params);
    if (openWindow == null || typeof (openWindow) == 'undefined')
    {
        alert('Your Browser`s Popup is block. Please Allow/Unblock Your Pop-Up From Browser`s Setting To Open This Link....');
    }
    else
    {
        if (reqType != "")
            window.location = "RedirectRequest.aspx?Type=" + reqType;
        openWindow.focus();
    }

}
function generateUUID()
{
    var d = new Date().getTime();
    var uuid = 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c)
    {
        var r = (d + Math.random() * 16) % 16 | 0;
        d = Math.floor(d / 16);
        return (c == 'x' ? r : (r & 0x7 | 0x8)).toString(16);
    });
    return uuid.toUpperCase();
}

function PrintPopUp(popUrl, w, h)
{

    var width = 0;
    var height = 0;
    var left = 0;
    var top = 0;
    if (w == 0)
    {
        width = screen.width;
        height = screen.height;
        left = 0;
        top = 0;
    }
    else
    {
        width = w;
        height = h;
        left = (screen.width - width) / 2;
        top = (screen.height - height) / 2;
    }
    var params = 'width=' + width + ', height=' + height;

    params += ', top=' + top + ', left=' + left;

    params += ', directories=no';

    params += ', fullscreen=no';

    params += ', addressbar = no';

    params += ', location=no';

    params += ', menubar=no';

    params += ', resizable=no';

    params += ', scrollbars=yes';

    params += ', titlebar = no';

    params += ', status=no';

    params += ', toolbar=no';

    var openWindow = window.open(popUrl, generateUUID(), params);
    if (openWindow == null || typeof (openWindow) == 'undefined')
    {
        alert('Your Browser`s Popup is block. Please Allow/Unblock Your Pop-Up From Browser`s Setting To Open This Link....');
    }
    else
    {

        openWindow.focus();
    }
    return false;
}
function MyLoadModalDivNow()
{

    var bcgDiv = document.getElementById("divBackground");
    var mydiv = document.getElementById("mydiv");

    bcgDiv.style.display = "block";
    mydiv.style.display = "block";
    return false;
}

function MyHideModalDiv()
{

    var bcgDiv = document.getElementById("divBackground");
    var mydiv = document.getElementById("mydiv");

    bcgDiv.style.display = "none";
    mydiv.style.display = "none";
    return false;
}