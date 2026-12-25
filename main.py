from models import Base, Drone, engine
Base.metadata.create_all(engine)

drone = Drone(
    id = 1,
    name = "Скаут",
    battery = 90,
    mission = "Исследование Марса"
)

print("Данные : ")
print(f"id: {drone.id}")
print(f"name: {drone.name}")
print(f"battery: {drone.battery}")
print(f"mission: {drone.mission}")