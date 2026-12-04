import socket

request = bytes.fromhex("00 01 00 00 00 06 10 02 00 FF 00 01")

with socket.create_connection(("127.0.0.1", 502), timeout=3) as s:
    s.sendall(request)
    response = s.recv(1024)