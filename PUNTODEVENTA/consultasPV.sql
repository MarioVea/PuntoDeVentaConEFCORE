-- insert into Productos (Id,Nombre,Precio) values (1,'Producto A',10.5);
-- insert into Productos (Id,Nombre,Precio) values (2,'Producto B',10.5);

insert into Categoria(Id,Nombre)values(2,'Categoria B');

insert into Proveedor(Id,Nombre)values(1,'Proveedor A');

insert into Producto(Id,Nombre,Precio,ProveedorId,CategoriaId)
values
(1,'Producto 1',20.5,1,1);

insert into Producto(Id,Nombre,Precio,ProveedorId,CategoriaId)
values
(2,'Producto 2',50,1,1);



insert into Cliente(Id,Nombre,PrimerApellido,SegundoApellido,Telefono)
values(1,'Mario','Soto','Vea','6871797700');
insert into Cliente(Id,Nombre,PrimerApellido,SegundoApellido,Telefono)
values(2,'Luis','Soto','Vea','6871797700');

insert into Ventas(Id,ClienteId,Fecha,total)
values(1,1,'11/03/2000',100);
insert into Ventas(Id,ClienteId,Fecha,total)
values(2,1,'13/03/2000',200);
insert into Ventas(Id,ClienteId,Fecha,total)
values(3,1,'13/14/2000',300);

insert into ProductosDetalles(VentaId,ProductoId,Cantidad,Precio,Subtotal)
values
(1,1,2,50,100);
insert into ProductosDetalles(VentaId,ProductoId,Cantidad,Precio,Subtotal)
values
(1,2,8,25,200);

select * from Categoria;
select * from Proveedor;
select * from Cliente;
select * from Producto;
select * from ProductosDetalles;
select * from Ventas;
delete from Ventas;


select c.Nombre,v.Fecha,p.Nombre,pd.Cantidad,pd.Precio,pd.Subtotal,v.Total from Ventas v 
inner join ProductosDetalles pd on pd.VentaId = v.Id
inner join Cliente c on c.Id = v.ClienteId
inner join Producto p on P.Id = pd.ProductoId;


update Ventas set Total = 300 where Id = 1;

select p.Nombre as Producto,c.Nombre as Categoria,pr.Nombre as Proveedor from Producto p
inner join Categoria c on p.CategoriaId = c.Id
inner join Proveedor pr on p.ProveedorId = pr.Id