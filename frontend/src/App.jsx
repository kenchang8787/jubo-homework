import { useEffect, useState } from 'react'
import { getPatients, getOrders, createOrder, updateOrder } from './api'
import {
  Container, Typography, List, ListItemButton, ListItemText, Dialog,
  DialogTitle, DialogContent, DialogActions, Button, TextField, Box, Stack, IconButton
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'

export default function App() {
  const [patients, setPatients] = useState([])
  const [selected, setSelected] = useState(null)
  const [orders, setOrders] = useState([])
  const [editing, setEditing] = useState({}) // {id: message}
  const [newOpen, setNewOpen] = useState(false)
  const [newMsg, setNewMsg] = useState('')

  useEffect(() => {
    getPatients().then(setPatients).catch(console.error)
  }, [])

  const openPatient = async (p) => {
    setSelected(p)
    const o = await getOrders(p.id)
    setOrders(o)
    setEditing({})
  }

  const saveAll = async () => {
    // update edited orders
    const updates = Object.entries(editing)
    for (const [id, message] of updates) {
      await updateOrder(Number(id), message)
    }
    // refresh
    const o = await getOrders(selected.id)
    setOrders(o)
    setEditing({})
    setNewOpen(false)
    setNewMsg('')
  }

  const createNew = async () => {
    if (!newMsg.trim()) return
    await createOrder(selected.id, newMsg.trim())
    const o = await getOrders(selected.id)
    setOrders(o)
    setNewMsg('')
    setNewOpen(false)
  }

  return (
    <Container maxWidth="md" sx={{ mt: 4 }}>
      <Typography variant="h4" gutterBottom>Patients</Typography>
      <List>
        {patients.map(p => (
          <ListItemButton key={p.id} onClick={() => openPatient(p)}>
            <ListItemText primary={`${p.id}. ${p.name}`} />
          </ListItemButton>
        ))}
      </List>

      <Dialog open={!!selected} onClose={() => setSelected(null)} fullWidth maxWidth="sm">
        <DialogTitle sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
          {selected ? `Orders for ${selected.name}` : 'Orders'}
          <IconButton aria-label="add" onClick={() => setNewOpen(true)}><AddIcon /></IconButton>
        </DialogTitle>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            {orders.map(o => (
              <Box key={o.id} sx={{ p: 1, border: '1px solid #eee', borderRadius: 1 }}>
                <TextField
                  fullWidth
                  label={`Order #${o.id}`}
                  value={editing[o.id] ?? o.message}
                  onChange={(e) => setEditing(prev => ({ ...prev, [o.id]: e.target.value }))}
                />
              </Box>
            ))}
            {/* New Order Dialog */}
            <Dialog open={newOpen} onClose={() => setNewOpen(false)} fullWidth maxWidth="sm">
              <DialogTitle>新增醫囑</DialogTitle>
              <DialogContent>
                <TextField fullWidth autoFocus label="Message" value={newMsg} onChange={e => setNewMsg(e.target.value)} />
              </DialogContent>
              <DialogActions>
                <Button onClick={() => setNewOpen(false)}>Cancel</Button>
                <Button onClick={createNew} variant="contained">Add</Button>
              </DialogActions>
            </Dialog>
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setSelected(null)}>Close</Button>
          <Button onClick={saveAll} variant="contained">Save</Button>
        </DialogActions>
      </Dialog>
    </Container>
  )
}
