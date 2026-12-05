select service_name, price
from services
where price > 2000
order by price desc;

update services
set price = 2200
where service_name = 'Диагностика ходовой';

delete from services
where service_name = 'Покраска детали';

select mechanic_id, count(*) as orders_count, sum(total_amount) as revenue
from orders
group by mechanic_id
order by mechanic_id;

select c.full_name, ca.brand, ca.plate_number
from clients as c
left join cars as ca on ca.client_id = c.client_id;

select m.full_name, o.created_at, o.total_amount
from orders as o
right join mechanics as m on m.mechanic_id = o.mechanic_id;

select ca.brand, ca.plate_number, o.created_at, o.total_amount
from cars as ca
inner join orders as o on o.car_id = ca.car_id;