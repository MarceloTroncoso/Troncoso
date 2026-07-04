<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="registroAlumnos.aspx.cs" Inherits="Troncoso.registroAlumnos" Culture="es-CL" UICulture="es-CL" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Registro de notas</title>
<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous"/>
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <h2 class="text-center mb-4 mt-3">Registro de notas</h2>
        
        <div class="row m-3"> 
            
            <div class="col-md-6">
                <div class="card shadow-sm">
                    <div class="card-header bg-primary text-white">
                        <h4>ingrese datos</h4>
                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <label class="form-label fw-bold">Rut:</label>
                            <asp:TextBox ID="rut" runat="server" CssClass="form-control" placeholder="Ej: 12345678-9"></asp:TextBox>   
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-bold">Nombre completo:</label>
                            <asp:TextBox  ID="nombre" runat="server" CssClass="form-control" placeholder="Ej: Juan Perez"></asp:TextBox>
                        </div>
                        <div class="row">
                            <div class="col-md-4 mb-3">
                                <label class="form-label fw-bold">Nota 1:</label>
                                <asp:TextBox ID="txtNota1" runat="server" CssClass="form-control" placeholder="Ej: 5,5" TextMode="Number" step="0.1" min="1.0" max="7.0"></asp:TextBox>
                            </div>
                            <div class="col-md-4 mb-3">
                                <label class="form-label fw-bold">Nota 2:</label>
                                <asp:TextBox ID="txtNota2" runat="server" CssClass="form-control" placeholder="Ej: 5,5" TextMode="Number" step="0.1" min="1.0" max="7.0"></asp:TextBox>
                            </div>
                            <div class="col-md-4 mb-3">
                                <label class="form-label fw-bold">Nota 3:</label>
                                <asp:TextBox ID="txtNota3" runat="server" CssClass="form-control" placeholder="Ej: 5,5" TextMode="Number" step="0.1" min="1.0" max="7.0"></asp:TextBox>
                            </div>
                        </div>
                            <div class="d-grid mt-3">
                                <asp:Button ID="btnCalcular" runat="server" Text="Calcular Promedio y Guardar" CssClass="btn btn-success btn-lg" OnClick="btnCalcular_Click1" />
                            </div>
                        <div class="mt-3 text-center">
                            <asp:Label ID="lblMensaje" runat="server" Font-Bold="True" Font-Size="Large"></asp:Label>
                        </div>
                      </div>
                </div>
            </div> <div class="col-md-6">
                <div class="card shadow-sm">
                    <div class="card-header bg-dark text-white">
                        <h4>Lista</h4>
                     </div>
                   <div class="card-body overflow-auto">
                        <asp:GridView ID="dgvAlumnos" runat="server" CssClass="table table-striped table-hover table-bordered" AutoGenerateColumns="True">
                   </asp:GridView>
                     </div>
                  </div>
               </div> </div> </form>
</body>
</html>