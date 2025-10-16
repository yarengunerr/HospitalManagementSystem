<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="OzenPres.Yonetim.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Hastane Yönetim Paneli</title>
    <link rel="shortcut icon" href="img/favicon.ico" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,400i,700&display=fallback" />
    <link rel="stylesheet" href="plugins/fontawesome-free/css/all.min.css" />
    <link rel="stylesheet" href="plugins/icheck-bootstrap/icheck-bootstrap.min.css" />
    <link rel="stylesheet" href="dist/css/adminlte.min.css" />
    
    <style>
        .login-page {
            background: #6cb3bb;
            background: radial-gradient(circle, rgb(255, 255, 255) 30%, #f79c71 70%, #f26622 100%);
        }
        .login-error-msg {
            margin: 10px 0 0 0;
            text-align: center;
            color:red;
        }
        .btn-submit {
            color: #fff;
            background-color: #f26622;
            border-color: #f26622;
            border-width: 2px;
            transition: all ease-in-out .3s;
        }

        .btn-submit:hover {
            color: #094a51;
            background-color: #fff;
            border-color: #f26622;
        }
    </style>
</head>
<body class="hold-transition login-page">
    <div class="login-box">

        <div class="card">
            <div class="card-body login-card-body">
                <p class="login-box-msg">Giriş Yapınız</p>

                <form runat="server" method="post" id="l_form">
                    <div class="input-group mb-3">
                        <asp:TextBox runat="server" ID="username" name="username" CssClass="form-control" placeholder="Kullanıcı Adı"></asp:TextBox>
                        <div class="input-group-append"><div class="input-group-text"><span class="fas fa-envelope"></span></div></div>
                    </div>
                    <div class="input-group mb-3">
                        <asp:TextBox runat="server" ID="password" name="password" TextMode="Password" CssClass="form-control" placeholder="Şifre"></asp:TextBox>
                        <div class="input-group-append"><div class="input-group-text"><span class="fas fa-lock"></span></div></div>
                    </div>
                    <div class="row">
                        <div class="col-8"></div>
                        <div class="col-4"><asp:Button runat="server" ID="btnGiris" CssClass="btn btn-submit btn-block" Text="Giriş" OnClick="btnGiris_Click" /></div>
                    </div>
                    <p class="login-error-msg">
                        <asp:Label runat="server" ID="lblSonuc"></asp:Label>
                    </p>
                </form>

            </div>
        </div>
    </div>

    <script src="plugins/jquery/jquery.min.js"></script>
    <script src="plugins/jquery-validation/jquery.validate.min.js"></script>
    <script src="plugins/jquery-validation/additional-methods.min.js"></script>
    <script src="plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script src="dist/js/adminlte.min.js"></script>

    <script>
        $(function () {
            $('#l_form').validate({
                rules: {
                    username: { required: true },
                    password: { required: true }
                },
                messages: {
                    name: { required: "Lütfen kullanıcı adı giriniz" },
                    password: { required: "Lütfen bir şifre girin" }
                },
                errorElement: 'span',
                errorPlacement: function (error, element) {
                    error.addClass('invalid-feedback');
                    element.closest('.form-group').append(error);
                },
                highlight: function (element, errorClass, validClass) {
                    $(element).addClass('is-invalid');
                },
                unhighlight: function (element, errorClass, validClass) {
                    $(element).removeClass('is-invalid');
                }
            });
        });
    </script>
</body>
</html>
