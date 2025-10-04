-- SQLite
select * from autores;

select * from editoriales;

select * from editoriales
where nombre = 'Planeta';
/* Id = 2*/

INSERT INTO libros (Título,Edición,EditorialId)
values ('Como atrapar al guasón',1975,2);




select * from libros;
select * from Editoriales



select l.*,e.Nombre from libros l
inner join
editoriales e on l.EditorialId = e.Id


select count(*) Cantidad_Registros from LibrosAutores;