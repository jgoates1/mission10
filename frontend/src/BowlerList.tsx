import { useEffect, useState } from 'react';
import type { Bowler } from './types'; //importing from Typescript definition

function BowlerList() {
    const [bowlers, setBowlers] = useState<Bowler[]>([]);

    // use effect collects the api json

    useEffect(() => {
        const fetchBowlers = async () => {
          const response = await fetch('http://localhost:5005/Bowler'); 
          const data = await response.json();
          setBowlers(data);
        };
    
        fetchBowlers();
      }, []); // The empty array [] means "only run this once when the component loads"

    // this is my table dynamically made through .map
    return (
        <>
            <br />
            <table>
                <thead>
                    <tr>
                        <th>Bowler Name</th>
                        <th>Team Name</th>
                        <th>Address</th>
                        <th>City</th>
                        <th>State</th>
                        <th>Zip</th>
                        <th>Phone Number</th>
                    </tr>
                </thead>
                <tbody>
                    {bowlers.map((b) => (
                        <tr key={b.bowlerID}>
                            <td>{b.bowlerFirstName} {b.bowlerMiddleInit} {b.bowlerLastName}</td>
                            <td>{b.team.teamName}</td>
                            <td>{b.bowlerAddress}</td>
                            <td>{b.bowlerCity}</td>
                            <td>{b.bowlerState}</td>
                            <td>{b.bowlerZip}</td>
                            <td>{b.bowlerPhoneNumber}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </>
    )
}

export default BowlerList;

