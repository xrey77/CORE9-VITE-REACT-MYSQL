import axios from 'axios';
import { useState, useEffect } from 'react';

const api = axios.create({
  baseURL: "http://localhost:5201",
  headers: {'Accept': 'application/json',
            'Content-Type': 'application/json'}
})


export default function Prodlist() {
  const [message, setMessage] = useState<string>('');
  const toDecimal = (number: any) => {
    const formatter = new Intl.NumberFormat('en-US', {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2,
    });
    return formatter.format(number);
  };

    const [page, setPage] = useState<number>(1);
    const [totpage, setTotpage] = useState<number>(0);
    const [totalrecs, setTotalrecs] = useState<number>(0);

    let [products, setProducts] = useState<[]>([]);

    const fetchProducts = async (pg: any) => {
     await api.get(`api/products/list/${pg}`)
      .then((res: any) => {
        setProducts(res.data.products);
        setTotpage(res.data.totpage);
        setPage(res.data.page);
        setTotalrecs(res.data.totalrecs);
      }, (error: any) => {
          if (error.response) {
            setMessage(error.response.data.message);
          } else {
            setMessage(error.message);
          }
          setTimeout(() => {
              setMessage('');
          }, 3000);
          return;
      });      
    }

    useEffect(() => {
      fetchProducts(page);
   },[]);

    const firstPage = (event: any) => {
        event.preventDefault();    
        let pg: number = 1;
        fetchProducts(pg);
        return;    
      }
    
      const nextPage = (event: any) => {
        event.preventDefault();    
        if (page === totpage) {
            return;
        }
        let pg = page;
        pg++;
        return fetchProducts(pg);
      }
    
      const prevPage = (event: any) => {
        event.preventDefault();    
        if (page === 1) {
          return;
          }
          let pg = page;
          pg--;
          return fetchProducts(pg);
      }
    
      const lastPage = (event: any) => {
        event.preventDefault();
        let pg  = totpage;
        return fetchProducts(pg);
      }  
  
  return (
    <div className="container">
            <h1 className="text-warning embossed mt-3">Products List</h1>
            <div className="text-white">{message}</div>
            <table className="table table-stripped table-hover"> 
            <thead>
                <tr>
                <th className='bg-warning' scope="col">#</th>
                <th className='bg-warning' scope="col">Descriptions</th>
                <th className='bg-warning' scope="col">Qty</th>
                <th className='bg-warning' scope="col">Unit</th>
                <th className='bg-warning' scope="col">Price</th>
                </tr>
            </thead>
            <tbody>

            {products.map((item) => {
            return (
              <tr key={item['id']}>
                 <td>{item['id']}</td>
                 <td>{item['descriptions']}</td>
                 <td>{item['qty']}</td>
                 <td>{item['unit']}</td>
                 <td><span className='text-danger'>&#8369;</span>{toDecimal(item['sellPrice'])}</td>
               </tr>
              );
            })}

            </tbody>
            </table>

            <nav aria-label="Page navigation example">
        <ul className="pagination sm">
          <li className="page-item"><a onClick={lastPage} className="page-link sm" href="/#">Last</a></li>
          <li className="page-item"><a onClick={prevPage} className="page-link sm" href="/#">Previous</a></li>
          <li className="page-item"><a onClick={nextPage} className="page-link sm" href="/#">Next</a></li>
          <li className="page-item"><a onClick={firstPage} className="page-link sm" href="/#">First</a></li>
          <li className="page-item page-link text-danger sm">Page&nbsp;{page} of&nbsp;{totpage}</li>

        </ul>
      </nav>
      <div className='text-warning'><strong>Total Records : {totalrecs}</strong></div>
    </div>    
  )
}
